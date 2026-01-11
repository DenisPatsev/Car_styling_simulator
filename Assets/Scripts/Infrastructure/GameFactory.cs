using Unity.VisualScripting;
using UnityEngine;

namespace Infrastructure
{
    public class GameFactory : MonoBehaviour
    {
        public static GameObject CreateObject(string objectPath, Vector3 position, Vector3 rotation)
        {
            GameObject newGameObject = Instantiate(Resources.Load<GameObject>(objectPath), position, Quaternion.Euler(rotation));
            
            return newGameObject;
        }
    }
}