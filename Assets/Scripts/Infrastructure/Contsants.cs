using UnityEngine;

namespace Infrastructure
{
    public static class Constants
    {
        public const string CarPath = "Prefabs/Car_combined";
        public const string CameraPivotPath = "Prefabs/CameraPivot";
        public const string ReflectorPath = "Prefabs/Reflector";
        
        public const string CarConfigurationSaveKey = "CarConfig";
        
        public const string CarBodyShaderPropertyName = "_BodyColor";

        public static Vector3 CarPosition = new Vector3(0, 0.451f, 0.028f);
        public static Vector3 CarRotation = new Vector3(0, 0, 0);

        public static Vector3 CameraPointsPosition = new Vector3(0, -0.497f, -0.4195571f);
        public static Vector3 CameraPointsRotation = new Vector3(0, 0, 0);

        public static Vector3 CameraPivotPosition = new Vector3(0, 0.05f, 0);
        public static Vector3 CameraPivotRotation = new Vector3(45, 0, 0);

        public static Vector3 ReflectorPosition = new Vector3(0, 0.02f, 0);

        public static Vector3 CameraBodyColorSettingPos = new Vector3(-3.934f, 2.662f, 5.573f);
        public static Vector3 CameraBodyColorSettingRot = new Vector3(14.972f,142.412f, -0.891f);
        public static float CameraBodyColorSettingFOV = 45f;
        public static Vector3 CameraWheelSettingPos = new Vector3(-2.53f, 0.51f, 2.73f);
        public static Vector3 CameraWheelSettingRot = new Vector3(0.562f, 113.353f, -1.302f);
        public static float CameraWheelSettingFOV = 50f;
        public static Vector3 CameraSpoilerSettingPos = new Vector3(-0.063f, 2.029f, -6.278f);
        public static Vector3 CameraSpoilerSettingRot = new Vector3(13.227f, 2.029f, -6.278f);
        public static float CameraSpoilerSettingFOV = 50f;
    }
}