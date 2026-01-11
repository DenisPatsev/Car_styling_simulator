using Infrastructure;
using UnityEngine;

public class CarColorChanger : MonoBehaviour
{
    [SerializeField] private MeshRenderer[] _meshRenderers;
    [SerializeField] private Color _color;
    [SerializeField] private Material _fakeCubemapMaterial;
    [SerializeField] private Material _cumebapMaterial;
    [SerializeField] private Camera _reflectionCamera;

    private MaterialPropertyBlock _materialPropertyBlock;
    
    private string _metallicPropertyName = "_Metallic";
    private string _roughnessPropertyName = "_Roughness";
    private SetColorState.ColorType _currentColorType;

    private void Awake()
    {
        _materialPropertyBlock = new MaterialPropertyBlock();
    }

    public void ChangeMaterial()
    {
        foreach (var renderer in _meshRenderers)
        {
            if (renderer.sharedMaterial == _cumebapMaterial)
            {
                _reflectionCamera.gameObject.SetActive(true);
                renderer.sharedMaterial = _fakeCubemapMaterial;
            }
            else
            {
                _reflectionCamera.gameObject.SetActive(false);
                renderer.sharedMaterial = _cumebapMaterial;
            }
        }
    }

    public void ChangeColor(Color color, string propertyName, string stringColorType)
    {
        switch (stringColorType)
        {
            case "Metallic":
                _currentColorType = SetColorState.ColorType.Metallic;
                break;
            case "Glossy":
                _currentColorType = SetColorState.ColorType.Glossy;
                break;
            case "Matte":
                _currentColorType = SetColorState.ColorType.Matte;
                break;
        }
        
        foreach (var renderer in _meshRenderers)
        {
            renderer.GetPropertyBlock(_materialPropertyBlock);

            switch (_currentColorType)
            {
                case SetColorState.ColorType.Metallic:
                    _materialPropertyBlock.SetColor(propertyName, color);
                    _materialPropertyBlock.SetFloat(_metallicPropertyName, 1);
                    _materialPropertyBlock.SetFloat(_roughnessPropertyName, 0);
                    break;
                case SetColorState.ColorType.Matte:
                    _materialPropertyBlock.SetColor(propertyName, color);
                    _materialPropertyBlock.SetFloat(_metallicPropertyName, 1);
                    _materialPropertyBlock.SetFloat(_roughnessPropertyName, 1);
                    break;
                case SetColorState.ColorType.Glossy:
                    _materialPropertyBlock.SetColor(propertyName, color);
                    _materialPropertyBlock.SetFloat(_metallicPropertyName, 0);
                    _materialPropertyBlock.SetFloat(_roughnessPropertyName, 0);
                    break;
            }
            
            _materialPropertyBlock.SetColor(propertyName, color);
            renderer.SetPropertyBlock(_materialPropertyBlock);
        }
    }
}