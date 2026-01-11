using UnityEngine;

[CreateAssetMenu(fileName = "CarConfigurationData", menuName = "Scriptable Objects/CarConfigurationData")]
public class CarConfigurationData : ScriptableObject
{
    public string carName;
    public string carModelPath;
    public string BodyColorType;
    public Color BodyColor;
    public Color TintColor;
    public Color NeonColor;
    public GameObject WheelsType;
    public GameObject SpoilerType;
    public float Clearance;
    public float TyresVolume;
}
