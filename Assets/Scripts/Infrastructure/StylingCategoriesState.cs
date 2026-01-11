using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Infrastructure
{
    public class StylingCategoriesState : IState
    {
        public StylingCategoriesState(GameBootstrapper bootstrapper, StateMachine stateMachine,
            UIEventsService uiEventsService)
        {
            _uiEventsService = uiEventsService;
            _bootstrapper = bootstrapper;
            _stateMachine = stateMachine;
        }
        
        private UIEventsService _uiEventsService;
        private CameraController _cameraController;
        private GameBootstrapper _bootstrapper;
        private StateMachine _stateMachine;
        private VisualElement _root;
        private VisualElement _stylingSections;
        private Button _carColorButton;
        private Button _wheelsButton;
        private Button _neonButton;
        private Button _tintingButton;
        private Button _spoilerButton;
        private Button _stylingBackButton;
        
        public void Enter()
        {
            _cameraController = _bootstrapper.GetObjectByType<CameraController>();
            ChangeScrollAnimatorState(true);
            Subscribe();
        }

        private void Subscribe()
        {
            _root = _uiEventsService.GarageMenuDocument.rootVisualElement;
            
            _carColorButton = _root.Q<Button>("CarColorButton");
            _wheelsButton = _root.Q<Button>("WheelsButton");
            _spoilerButton = _root.Q<Button>("SpoilerChangeButton");
            _tintingButton = _root.Q<Button>("TintingButton");
            _stylingSections = _root.Q<VisualElement>("StylingSections");
            _neonButton = _root.Q<Button>("NeonButton");
            _stylingBackButton = _root.Q<Button>("StylingBackButton");
            
            _stylingSections.style.display = DisplayStyle.Flex;
            
            _stylingBackButton.clicked += OnStylingBackButtonClicked;
            _carColorButton.clicked += OnCarColorButtonClicked;
            _wheelsButton.clicked += OnWheelsButtonClicked;
            _spoilerButton.clicked += OnSpoilerButtonClicked;
            _tintingButton.clicked += OnTintingButtonClicked;
            _neonButton.clicked += OnNeonButtonClicked;
            
        }
        
        private void OnStylingBackButtonClicked()
        {
            _stylingSections.style.display = DisplayStyle.None;
            _cameraController.SetInteractiveMode();
            ChangeScrollAnimatorState(false);
            
            _stateMachine.Enter<GarageMenuState>();
        }

        private void OnCarColorButtonClicked()
        {
            _cameraController.MoveToTarget(Constants.CameraBodyColorSettingPos, Constants.CameraBodyColorSettingRot, Constants.CameraBodyColorSettingFOV, true, 2);
            _stateMachine.Enter<SetColorState>();
        }

        private void OnWheelsButtonClicked()
        {
            _cameraController.MoveToTarget(Constants.CameraWheelSettingPos, Constants.CameraWheelSettingRot, Constants.CameraWheelSettingFOV, true, 2);
            
        }

        private void OnSpoilerButtonClicked()
        {
            _cameraController.MoveToTarget(Constants.CameraSpoilerSettingPos, Constants.CameraSpoilerSettingRot, Constants.CameraSpoilerSettingFOV, true, 2);;
        }

        private void OnTintingButtonClicked()
        {
            _cameraController.MoveToTarget(Constants.CameraBodyColorSettingPos, Constants.CameraBodyColorSettingRot, Constants.CameraBodyColorSettingFOV, true, 2);
        }

        private void OnNeonButtonClicked()
        {
            _cameraController.MoveToTarget(Constants.CameraBodyColorSettingPos, Constants.CameraBodyColorSettingRot, Constants.CameraBodyColorSettingFOV, true, 2);
        }
        
        private void ChangeScrollAnimatorState(bool isOn)
        {
            _uiEventsService.garageScrollView.enabled = isOn;
        }
        

        private void Unsubscribe()
        {
            _stylingBackButton.clicked -= OnStylingBackButtonClicked;
            _carColorButton.clicked -= OnCarColorButtonClicked;
            _wheelsButton.clicked -= OnWheelsButtonClicked;
            _spoilerButton.clicked -= OnSpoilerButtonClicked;
            _tintingButton.clicked -= OnTintingButtonClicked;
            _neonButton.clicked -= OnNeonButtonClicked;
        }

        public void Exit()
        {
            ChangeScrollAnimatorState(false);
            Unsubscribe();
        }
    }
}