using Infrastructure;
using UnityEngine;

public class CarService : MonoBehaviour
{
    [SerializeField] private CarConfigurationData[] _carConfigurationData;

    private CarConfigurationData _currentCarConfigurationData;
    private GameObject _cameraPointsRoot;
    private GameBootstrapper _bootstrapper;
    private GameObject _car;
    private PlanarReflectionController _planarReflectionController;
    private CarColorChanger _carColorChanger;

    public CarConfigurationData CurrentCarConfigurationData => _currentCarConfigurationData;
    public GameObject Car => _car;

    public void SaveCarConfigurationData()
    {
        PlayerPrefs.SetString(Constants.CarConfigurationSaveKey, _currentCarConfigurationData.ToString());
    }

    private void LoadCarConfigurationData()
    {
        string carName = PlayerPrefs.GetString(Constants.CarConfigurationSaveKey, "");

        if (carName == "")
        {
            _currentCarConfigurationData = _carConfigurationData[0];
            return;
        }

        foreach (var carData in _carConfigurationData)
        {
            if (carData.carName == carName)
                _currentCarConfigurationData = carData;
        }
    }

    private void CreateCameraPivot()
    {
        GameObject cameraPivot = GameFactory.CreateObject(Constants.CameraPivotPath, Constants.CameraPivotPosition,
            Constants.CameraPivotRotation);

        CameraController cameraController = cameraPivot.GetComponent<CameraController>();
        cameraController.InitializeCameraPoints(_cameraPointsRoot.transform);
        _bootstrapper.SceneObjects.Add(cameraController.gameObject);
    }

    private void InitializeReflectionCameraTarget()
    {
        _planarReflectionController.target = _car.transform;
    }

    public void CreateCar(GameBootstrapper gameBootstrapper)
    {
        LoadCarConfigurationData();

        _car = GameFactory.CreateObject(_currentCarConfigurationData.carModelPath, Constants.CarPosition,
            Constants.CarRotation);
        GameObject cameraPointsRoot = new GameObject("CameraPointsRoot");
        _cameraPointsRoot = cameraPointsRoot;
        _cameraPointsRoot.transform.SetParent(_car.transform);
        _bootstrapper = gameBootstrapper;
        _bootstrapper.SceneObjects.Add(_car);
        
        _carColorChanger = _car.GetComponent<CarColorChanger>();

        CreateCameraPivot();
        
        if(_planarReflectionController != null)
            InitializeReflectionCameraTarget();
        
        _carColorChanger.ChangeColor(_currentCarConfigurationData.BodyColor, Constants.CarBodyShaderPropertyName, _currentCarConfigurationData.BodyColorType);
    }
}