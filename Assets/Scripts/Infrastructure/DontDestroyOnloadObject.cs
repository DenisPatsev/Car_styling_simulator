using UnityEngine;

namespace Infrastructure
{
    public class DontDestroyOnloadObject : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}