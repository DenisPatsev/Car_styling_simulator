using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class GarageScrollView : MonoBehaviour
{
    [SerializeField] private UIDocument _document;
    [Range(0, 1)]public float fadePower;
    [Range(0, 1)]public float minScale;

    private VisualElement _root;
    private ScrollView _scrollView;
    private VisualElement _contentContainer;
    
    private void OnEnable()
    {
        _root = _document.rootVisualElement;
        
        _scrollView = _root.Q<ScrollView>("SectionsScroller");
        _scrollView.horizontalScroller.valueChanged += OnScrollValueChanged;

        StartCoroutine(Starter());
    }

    private void OnDisable()
    {
        _scrollView.horizontalScroller.valueChanged -= OnScrollValueChanged;
    }

    private void OnScrollValueChanged(float value)
    {
        AnimateScrollViewContent();
    }

    private IEnumerator Starter()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        
        AnimateScrollViewContent();
    }

    public void AnimateScrollViewContent()
    {
        foreach (var child in _scrollView.Children())
        {
            float childCenter = child.worldBound.center.x;
            
            float distance = Mathf.Clamp01(Mathf.Abs(_scrollView.worldBound.center.x - childCenter)/(_scrollView.worldBound.width/2));
            float normalizedDistance = 1 - distance;
            
            child.style.opacity = Mathf.Lerp(fadePower, 1.0f, normalizedDistance);
            
            float scale = Mathf.Lerp(1.0f, minScale, distance);
            
            child.style.scale = new Vector2(scale, scale);
        }
    }
}
