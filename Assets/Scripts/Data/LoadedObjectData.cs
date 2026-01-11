using UnityEngine;

[CreateAssetMenu(fileName = "LoadedObjectData", menuName = "Scriptable Objects/LoadedObjectData")]
public class LoadedObjectData : ScriptableObject
{
    public string objectPath;
    public Vector3 position;
    public Vector3 rotation;
}
