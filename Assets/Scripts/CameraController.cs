using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Transform _cameraPivot;
    [SerializeField] private CameraPointData _cameraPointData;

    [Header("Rotation Settings")] [SerializeField]
    private float _rotationSpeed = 2f;

    [SerializeField] private Vector2 _xRotationRange = new Vector2(-30f, 30f);

    [Header("Zoom Settings")] [SerializeField]
    private float _zoomSpeed = 10f;

    [SerializeField] private float _initialZoom;

    [SerializeField] private Vector2 _zoomRange = new Vector2(-10f, -2f);

    [Header("Smoothing Settings")] [SerializeField]
    private float _rotationSmoothTime = 0.1f;

    [SerializeField] private bool _isAutoMotion;
    [SerializeField] private float _autoMoveCooldown;

    public enum CameraState
    {
        Manual,
        Auto
    }

    private float _targetXRotation;
    private float _targetYRotation;
    private float _targetZoom;

    private float _currentXRotation;
    private float _currentYRotation;
    private float _xRotationVelocity;
    private float _yRotationVelocity;

    private float _idleTimer;
    private float _autoMovingTimer;

    private bool _isInteractive;

    private Coroutine _smoothMovementCoroutine;
    private Vector3 _initialCameraLocalPosition;
    private CameraState _state;
    private Transform _cameraPointsRoot;
    private CameraPoint _currentPoint;
    private List<CameraPoint> _cameraPoints;

    public event UnityAction<bool> OnAutomaticalMoveStart;
    public event UnityAction<bool> OnManualMoveStart;

    private void Start()
    {
        _autoMovingTimer = 0f;
        _isInteractive = true;
        _state = CameraState.Manual;
        _currentXRotation = _cameraPivot.localEulerAngles.x;
        _currentYRotation = _cameraPivot.localEulerAngles.y;
        _targetXRotation = _currentXRotation;
        _targetYRotation = _currentYRotation;

        _initialCameraLocalPosition = _mainCamera.transform.localPosition;
        _targetZoom = _initialZoom;
    }

    private void Update()
    {
        if (!_isInteractive)
            return;

        HandleInput();
        ApplyRotationAndZoom();
        MoveAutomatically();
    }

    public void InitializeCameraPoints(Transform cameraPointsRoot)
    {
        _cameraPoints = new List<CameraPoint>();
        _cameraPoints = _cameraPointData.points;
        _cameraPointsRoot = cameraPointsRoot;

        for (int i = 0; i < _cameraPoints.Count; i++)
        {
            GameObject cameraPointTransform = Instantiate(new GameObject("cameraPoint_" + i), _cameraPivot.position,
                Quaternion.identity);
            cameraPointTransform.transform.SetParent(_cameraPointsRoot);
            cameraPointTransform.transform.localPosition = _cameraPointData.points[i].initialPosition;
            cameraPointTransform.transform.localRotation = Quaternion.Euler(_cameraPointData.points[i].initialRotation);
            _cameraPoints[i].transform = cameraPointTransform.transform;
        }

        _currentPoint = _cameraPoints[0];
    }

    public void MoveToTarget(Vector3 targetPosition, Vector3 targetRotation, float FOV, bool isLookToPivot,
        float lerpTime)
    {
        if (_smoothMovementCoroutine != null)
            StopCoroutine(_smoothMovementCoroutine);

        _smoothMovementCoroutine =
            StartCoroutine(SmoothMover(targetPosition, targetRotation, FOV, isLookToPivot, lerpTime));
    }

    public void SetInteractiveMode()
    {
        if(_isInteractive)
            return;
        
        if (_smoothMovementCoroutine != null)
            StopCoroutine(_smoothMovementCoroutine);

        _mainCamera.transform.SetParent(_cameraPivot);
        _mainCamera.transform.localPosition = _initialCameraLocalPosition;
        _isInteractive = true;
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
            OnManualMoveStart?.Invoke(true);

        if (Input.GetMouseButton(0))
        {
            _state = CameraState.Manual;
            _mainCamera.transform.parent = _cameraPivot;
            _mainCamera.transform.localPosition = new Vector3(0, 0, _mainCamera.transform.localPosition.z);

            _targetXRotation -= Input.GetAxis("Mouse Y") * _rotationSpeed;
            _targetYRotation += Input.GetAxis("Mouse X") * _rotationSpeed;

            _targetXRotation = Mathf.Clamp(_targetXRotation, _xRotationRange.x, _xRotationRange.y);
            _idleTimer = 0;
        }

        if (_state != CameraState.Manual)
            return;

        _idleTimer += Time.deltaTime;
        _targetZoom += Input.GetAxis("Mouse ScrollWheel") * _zoomSpeed * Time.deltaTime;
        _targetZoom = Mathf.Clamp(_targetZoom, _zoomRange.x, _zoomRange.y);

        if (_idleTimer >= _autoMoveCooldown)
        {
            OnAutomaticalMoveStart?.Invoke(false);
            _state = CameraState.Auto;
            SwitchCameraPosition();
        }
    }

    private void ApplyRotationAndZoom()
    {
        if (_state != CameraState.Manual)
            return;

        _currentXRotation = Mathf.SmoothDamp(_currentXRotation, _targetXRotation, ref _xRotationVelocity,
            _rotationSmoothTime);
        _currentYRotation = Mathf.SmoothDamp(_currentYRotation, _targetYRotation, ref _yRotationVelocity,
            _rotationSmoothTime);

        _cameraPivot.localEulerAngles = new Vector3(_currentXRotation, _currentYRotation, 0);

        Vector3 newCameraPos = _mainCamera.transform.localPosition;
        newCameraPos.z = Mathf.Lerp(newCameraPos.z, _targetZoom, _zoomSpeed * Time.deltaTime);
        _mainCamera.transform.localPosition = newCameraPos;

        _mainCamera.transform.LookAt(_cameraPivot);
    }

    private void MoveAutomatically()
    {
        if (_state != CameraState.Auto)
            return;

        _mainCamera.transform.localPosition += _currentPoint.moveSpeed * Time.deltaTime;

        if (!_currentPoint.isLookToTarget)
            _mainCamera.transform.rotation *= Quaternion.Euler(_currentPoint.rotationSpeed * Time.deltaTime);

        _mainCamera.fieldOfView += _currentPoint.fovChangeSpeed * Time.deltaTime;

        _autoMovingTimer += Time.deltaTime;

        if (_currentPoint.isLookToTarget)
            _mainCamera.transform.LookAt(_cameraPivot);

        if (_autoMovingTimer >= _currentPoint.moveDuration)
            SwitchCameraPosition();
    }

    private void SwitchCameraPosition()
    {
        int index;
        index = Random.Range(0, _cameraPoints.Count);

        while (_cameraPoints[index] == _currentPoint)
        {
            index = Random.Range(0, _cameraPoints.Count);
        }

        if (!_cameraPoints[index].transform.gameObject.activeSelf)
            return;

        _currentPoint = _cameraPoints[index];

        _mainCamera.transform.parent = _currentPoint.transform;
        _mainCamera.transform.localPosition = Vector3.zero;
        _mainCamera.transform.localRotation = Quaternion.identity;
        _mainCamera.fieldOfView = _currentPoint.fov;

        _autoMovingTimer = 0f;
    }

    private IEnumerator SmoothMover(Vector3 targetPosition, Vector3 targetRotation, float FOV, bool isLookToPivot,
        float lerpTime)
    {
        _isInteractive = false;
        _mainCamera.fieldOfView = FOV;
        _mainCamera.transform.parent = null;

        while (Vector3.Distance(_mainCamera.transform.position, targetPosition) > 0.01f &&
               Vector3.Distance(_mainCamera.transform.eulerAngles, targetRotation) > 0.01f)
        {
            _mainCamera.transform.position =
                Vector3.Lerp(_mainCamera.transform.position, targetPosition, lerpTime * Time.deltaTime);

            if (!isLookToPivot)
                _mainCamera.transform.eulerAngles = Vector3.Lerp(_mainCamera.transform.eulerAngles, targetRotation,
                    lerpTime * Time.deltaTime);
            else
                _mainCamera.transform.LookAt(_cameraPivot);

            yield return null;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (_cameraPoints == null)
            return;

        foreach (var point in _cameraPoints)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(point.transform.position, 0.1f);
            Gizmos.color = Color.lightGreen;
            Gizmos.DrawLine(point.transform.position, point.transform.position + point.transform.forward);
        }
    }
#endif
}

[Serializable]
public class CameraPoint
{
    public Transform transform;
    public Vector3 initialPosition;
    public Vector3 initialRotation;
    public Vector3 moveSpeed;
    public Vector3 rotationSpeed;
    public float fov;
    public float fovChangeSpeed;
    public float moveDuration;
    public bool isLookToTarget;
}