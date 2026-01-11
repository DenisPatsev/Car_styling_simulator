using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Infrastructure
{
    public class SetColorState : IState
    {
        public SetColorState(GameBootstrapper gameBootstrapper, UIEventsService uiEventsService,
            StateMachine stateMachine)
        {
            _bootstrapper = gameBootstrapper;
            _uiEventsService = uiEventsService;
            _stateMachine = stateMachine;
        }

        private CarColorChanger _carColorChanger;
        private UIEventsService _uiEventsService;
        private GameBootstrapper _bootstrapper;
        private StateMachine _stateMachine;
        private Dictionary<Button, System.Action> _actions = new Dictionary<Button, System.Action>();
        private List<Button> _buttons = new List<Button>();
        private ColorType _colorType;
        private List<ColorType> _colorTypes = new List<ColorType>();
        private Color _currentColor;
        private int _currentColorIndex;
        private string _bodyColorPropertyName;

        public enum ColorType
        {
            Metallic,
            Matte,
            Glossy,
        }

        private VisualElement _root;
        private VisualElement _colorPickingPanel;
        private VisualElement _scroll;
        private Button _color1;
        private Button _color2;
        private Button _color3;
        private Button _color4;
        private Button _color5;
        private Button _color6;
        private Button _color7;
        private Button _color8;
        private Button _backButton;
        private Button _leftSwitchButton;
        private Button _rightSwitchButton;
        private Label _colorTypeLabel;

        public void Enter()
        {
            _carColorChanger = _bootstrapper.GetObjectByType<CarColorChanger>();
            _bodyColorPropertyName = Constants.CarBodyShaderPropertyName;
            Subscribe();
        }

        private void Subscribe()
        {
            _root = _uiEventsService.GarageMenuDocument.rootVisualElement;
            _colorPickingPanel = _root.Q<VisualElement>("ColorPickingPanel");
            _scroll = _root.Q<ScrollView>("SectionsScroller");
            _backButton = _root.Q<Button>("StylingBackButton");

            _colorTypes.Add(ColorType.Metallic);
            _colorTypes.Add(ColorType.Glossy);
            _colorTypes.Add(ColorType.Matte);

            _colorType = ParseColorTypeFromString(_bootstrapper.CarService.CurrentCarConfigurationData.BodyColorType);
            _currentColor = _bootstrapper.CarService.CurrentCarConfigurationData.BodyColor;

            _colorPickingPanel.style.display = DisplayStyle.Flex;
            _scroll.style.display = DisplayStyle.None;

            _color1 = _colorPickingPanel.Q<Button>("Color_1");
            _buttons.Add(_color1);
            _color2 = _colorPickingPanel.Q<Button>("Color_2");
            _buttons.Add(_color2);
            _color3 = _colorPickingPanel.Q<Button>("Color_3");
            _buttons.Add(_color3);
            _color4 = _colorPickingPanel.Q<Button>("Color_4");
            _buttons.Add(_color4);
            _color5 = _colorPickingPanel.Q<Button>("Color_5");
            _buttons.Add(_color5);
            _color6 = _colorPickingPanel.Q<Button>("Color_6");
            _buttons.Add(_color6);
            _color7 = _colorPickingPanel.Q<Button>("Color_7");
            _buttons.Add(_color7);
            _color8 = _colorPickingPanel.Q<Button>("Color_8");
            _buttons.Add(_color8);

            _leftSwitchButton = _colorPickingPanel.Q<Button>("LeftSwitchButton");
            _rightSwitchButton = _colorPickingPanel.Q<Button>("RightSwitchButton");
            _colorTypeLabel = _colorPickingPanel.Q<Label>("ColorTypeLabel");

            _backButton.clicked += OnBackButtonClicked;
            _rightSwitchButton.clicked += OnRightSwitchButtonClicked;
            _leftSwitchButton.clicked += OnLeftSwitchButtonClicked;

            foreach (var button in _buttons)
            {
                Action callBack = () => OnColorButtonClick(_bodyColorPropertyName, button);

                _actions.Add(button, callBack);

                button.clicked += callBack;
            }
        }

        private void Unsubscribe()
        {
            foreach (var action in _actions)
            {
                action.Key.clicked -= action.Value;
            }

            _actions.Clear();
            _colorTypes.Clear();

            _colorPickingPanel.style.display = DisplayStyle.None;
            _scroll.style.display = DisplayStyle.Flex;

            _backButton.clicked -= OnBackButtonClicked;
            _rightSwitchButton.clicked -= OnRightSwitchButtonClicked;
            _leftSwitchButton.clicked -= OnLeftSwitchButtonClicked;
        }

        private void OnRightSwitchButtonClicked()
        {
            _currentColorIndex++;

            if (_currentColorIndex >= _colorTypes.Count)
                _currentColorIndex = 0;

            _colorType = _colorTypes[_currentColorIndex];

            OnColorButtonClick(_bodyColorPropertyName);
        }

        private void OnLeftSwitchButtonClicked()
        {
            _currentColorIndex--;

            if (_currentColorIndex < 0)
                _currentColorIndex = _colorTypes.Count - 1;

            _colorType = _colorTypes[_currentColorIndex];

            OnColorButtonClick(_bodyColorPropertyName);
        }

        private ColorType ParseColorTypeFromString(string stringColorType)
        {
            ColorType colorType = _colorTypes[0];

            switch (stringColorType)
            {
                case "Metallic":
                    colorType = ColorType.Metallic;
                    break;
                case "Glossy":
                    colorType = ColorType.Glossy;
                    break;
                case "Matte":
                    colorType = ColorType.Matte;
                    break;
            }

            for (int i = 0; i < _colorTypes.Count; i++)
            {
                if(_colorTypes[i] == colorType)
                    _currentColorIndex = i;
            }
            
            return colorType;
        }

        private void OnBackButtonClicked()
        {
            _stateMachine.Enter<StylingCategoriesState>();
        }

        private void OnColorButtonClick(string propertyName, Button clickedButton = null)
        {
            if (clickedButton != null)
                _currentColor = clickedButton.resolvedStyle.backgroundColor;

            _carColorChanger.ChangeColor(_currentColor, propertyName, _colorType.ToString());
            _bootstrapper.CarService.CurrentCarConfigurationData.BodyColor = _currentColor;
            _bootstrapper.CarService.CurrentCarConfigurationData.BodyColorType = _colorType.ToString();
            _colorTypeLabel.text = _colorType.ToString();
        }

        public void Exit()
        {
            Unsubscribe();
        }
    }
}