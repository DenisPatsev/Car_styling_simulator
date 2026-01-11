using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Infrastructure
{
    public class GameBootstrapper : MonoBehaviour, ICoroutineRunner
    {
        [SerializeField] private UIEventsService _uiEventsService;
        [SerializeField] private CarService _carService;
        
        private StateMachine _stateMachine;
        private SceneLoader _sceneLoader;
        private List<GameObject> _sceneObjects = new List<GameObject>();
        public List<GameObject> SceneObjects => _sceneObjects;
        public CarService CarService => _carService;

        private void Awake()
        {
            _sceneLoader = new SceneLoader(this);
            _stateMachine = new StateMachine(this, _uiEventsService, _sceneLoader);
            
            _stateMachine.Enter<GameLoadState>();
        }

        public TType GetObjectByType<TType>()
        {
            foreach (GameObject obj in _sceneObjects)
            {
               TType type = obj.GetComponent<TType>();
               
               if(type != null)
                   return type;
            }
            
            return default;
        }

        public void DeleteObjectByType<TType>()
        {
            foreach (GameObject obj in _sceneObjects.ToList())
            {
                TType type = obj.GetComponent<TType>();
               
                if(type != null)
                    _sceneObjects.Remove(obj);
            }
        }
    }
}