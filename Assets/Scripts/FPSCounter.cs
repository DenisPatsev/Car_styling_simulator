using System;
using Tayx.Graphy.Utils.NumString;
using UnityEngine;
using UnityEngine.UIElements;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private float _updateInterval;
    [SerializeField] private UIDocument _document;

    private int _frameCount;
    private float _elapsedTime;
    private float _fps;

    private VisualElement _root;
    private Label _fpsCounter;

    private void Awake()
    {
        _frameCount = 0;
        _elapsedTime = 0;
        _fps = 0;
        _root = _document.rootVisualElement;
        Application.targetFrameRate = 120;
        _fpsCounter = _root.Q<Label>("FPSCounter");
    }

    private void Update()
    {
        _frameCount++;
        _elapsedTime += Time.unscaledDeltaTime;

        if (_elapsedTime >= _updateInterval)
        {
            _fps = _frameCount / _elapsedTime;
            _frameCount = 0;
            _elapsedTime = 0;
            
            _fpsCounter.text = "FPS: " + _fps.ToInt();
        }
    }
}