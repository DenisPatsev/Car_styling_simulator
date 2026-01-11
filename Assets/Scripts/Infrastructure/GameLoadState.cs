using UnityEngine;

namespace Infrastructure
{
    public class GameLoadState : IState
    {
        public GameLoadState(GameBootstrapper bootstrapper, StateMachine stateMachine, UIEventsService uiEventsService, SceneLoader sceneLoader)
        {
            _bootstrapper = bootstrapper;
            _stateMachine = stateMachine;
            _uiEventsService = uiEventsService;
            _sceneLoader = sceneLoader;
        }
        
        private GameBootstrapper _bootstrapper;
        private StateMachine _stateMachine;
        private UIEventsService _uiEventsService;
        private SceneLoader _sceneLoader;
        
        private PlanarReflectionController _planarReflectionController;
        private Camera _reflectionCamera;
        
        public void Enter()
        {
            _sceneLoader.LoadScene("MainScene", OnSceneLoaded);
        }
        
        private void CreateCar()
        {
            _bootstrapper.DeleteObjectByType<CarColorChanger>();
            _bootstrapper.DeleteObjectByType<CameraController>();
            
            _bootstrapper.CarService.CreateCar(_bootstrapper);
        }

        private void CreateReflector()
        {
            GameObject reflector = GameFactory.CreateObject(Constants.ReflectorPath, Constants.ReflectorPosition,
                Vector3.zero);
            
            _planarReflectionController = reflector.GetComponent<PlanarReflectionController>();
            _reflectionCamera = reflector.GetComponentInChildren<Camera>();
            _planarReflectionController.target = _bootstrapper.CarService.Car.transform;
            _planarReflectionController.reflectionCamera = _reflectionCamera;
            _bootstrapper.SceneObjects.Add(_planarReflectionController.gameObject);
            _bootstrapper.SceneObjects.Add(_reflectionCamera.gameObject);
        }

        private void OnSceneLoaded()
        {
            CreateGameWorld();
            
            _stateMachine.Enter<GarageMenuState>();

        }

        private void CreateGameWorld()
        {
            CreateCar();
            CreateReflector();
        }
        public void Exit()
        {
            
        }
    }
}