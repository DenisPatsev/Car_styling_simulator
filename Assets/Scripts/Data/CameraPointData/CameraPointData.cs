using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CameraPointData", menuName = "Scriptable Objects/CameraPointData")]
public class CameraPointData : ScriptableObject
{
    public List<CameraPoint> points;
}
