using UnityEngine;
using UnityEngine.Serialization;

public class PlanarReflectionController : MonoBehaviour
{
    public Camera reflectionCamera;
    public Transform target;
    public RenderTexture planarRenderTexture;
    public RenderTexture fakeCubemapRenderTexture;
    public Vector3 rotationOffset;
    public Resolution reflectionResolution = Resolution.VeryLow128;

    private Camera _mainCamera;
    private Vector2 _resolution;

    public enum Resolution
    {
        VeryLow128 = 128,
        Low256 = 256,
        Medium512 = 512,
        High1024 = 1024,
    }

    private void OnEnable()
    {
        InitMainCamera();
        planarRenderTexture.format = RenderTextureFormat.ARGB32;
        fakeCubemapRenderTexture.format = RenderTextureFormat.ARGB32;
    }

    private void OnValidate()
    {
        ChangeResolution();
    }

    private void LateUpdate()
    {
        if (_mainCamera == null)
        {
            InitMainCamera();
            return;
        }

        reflectionCamera.transform.position = new Vector3(_mainCamera.transform.position.x,
            -_mainCamera.transform.position.y + transform.position.y, _mainCamera.transform.position.z);
        reflectionCamera.transform.LookAt(target);

        reflectionCamera.transform.parent = _mainCamera.transform.parent;
        reflectionCamera.fieldOfView = _mainCamera.fieldOfView;
    }

    private void InitMainCamera()
    {
        _mainCamera = Camera.main;

        if (_mainCamera != null)
        {
            ChangeResolution();
        }
    }

    private void ChangeResolution()
    {
        if (_mainCamera == null)
            return;

        planarRenderTexture.Release();
        fakeCubemapRenderTexture.Release();
        _resolution = new Vector2(_mainCamera.pixelWidth, _mainCamera.pixelHeight);
        int resolution = 128;

        switch (reflectionResolution)
        {
            case Resolution.VeryLow128:
            {
                resolution = 128;
                break;
            }
            case Resolution.Low256:
            {
                resolution = 256;
                break;
            }
            case Resolution.Medium512:
            {
                resolution = 512;
                break;
            }
            case Resolution.High1024:
            {
                resolution = 1024;
                break;
            }
        }

        planarRenderTexture.width = Mathf.RoundToInt(_resolution.x) * resolution / Mathf.RoundToInt(_resolution.y);
        planarRenderTexture.height = resolution;
        fakeCubemapRenderTexture.width = Mathf.RoundToInt(_resolution.x) * resolution / Mathf.RoundToInt(_resolution.y);
        fakeCubemapRenderTexture.height = resolution;
    }
}