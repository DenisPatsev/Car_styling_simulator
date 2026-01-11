using UnityEngine;
using UnityEngine.UIElements;

namespace Infrastructure
{
    public class GarageMenuState : IState
    {
        public GarageMenuState(GameBootstrapper bootstrapper, StateMachine stateMachine, UIEventsService uiEventsService)
        {
            _uiEventsService = uiEventsService;
            _bootstrapper = bootstrapper;
            _stateMachine = stateMachine;
        }

        private UIEventsService _uiEventsService;
        private StateMachine _stateMachine;
        private GameBootstrapper _bootstrapper;
        private CameraController _cameraController;
        private VisualElement _root;
        private VisualElement _mainGarageMenu;
        private Button _stylingButton;
        private Button _carChangeButton;
        private Button _changeMaterialButton;
        private Coroutine _coroutine;
        private CarColorChanger _carColorChanger;


        public void Enter()
        {
            _cameraController = _bootstrapper.GetObjectByType<CameraController>();
            _carColorChanger  = _bootstrapper.GetObjectByType<CarColorChanger>();
            
            Subscribe();
            // OnStylingBackButtonClicked();
            _mainGarageMenu.style.display = DisplayStyle.Flex;
            
            _coroutine =
                _uiEventsService.StartCoroutine(UIAnimationService.Slide(_mainGarageMenu, new Vector2(-400, 0), 6f));
        }

        private void Subscribe()
        {
            _root = _uiEventsService.GarageMenuDocument.rootVisualElement;

            _mainGarageMenu = _root.Q<VisualElement>("MainSections");
      
            _stylingButton = _root.Q<Button>("StylingButton");
            _carChangeButton = _root.Q<Button>("CarChangingButton");
            _changeMaterialButton = _root.Q<Button>("ChangeColorButton");
           

            _stylingButton.clicked += OnStylingSectionsButtonClicked;
            _cameraController.OnAutomaticalMoveStart += ChangeUIVisibleState;
            _cameraController.OnManualMoveStart += ChangeUIVisibleState;
            _changeMaterialButton.clicked += OnMaterialChangeButtonClicked;
        }

        private void OnStylingSectionsButtonClicked()
        {
            _mainGarageMenu.style.display = DisplayStyle.None;
            _stateMachine.Enter<StylingCategoriesState>();
        }

        private void OnMaterialChangeButtonClicked()
        {
            _carColorChanger.ChangeMaterial();
        }

        private void ChangeUIVisibleState(bool state)
        {
            _uiEventsService.ChangeUIVisibleState(_root, state);
        }

        private void Unsubscribe()
        {
            _stylingButton.clicked -= OnStylingSectionsButtonClicked;
           
            _cameraController.OnAutomaticalMoveStart -= ChangeUIVisibleState;
            _cameraController.OnManualMoveStart  -= ChangeUIVisibleState;
            _changeMaterialButton.clicked -= OnMaterialChangeButtonClicked;
        }

        public void Exit()
        {
            Unsubscribe();
        }
    }
}