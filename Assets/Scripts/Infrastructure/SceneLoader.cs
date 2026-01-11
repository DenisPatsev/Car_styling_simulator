using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Infrastructure
{
    public class SceneLoader
    {
        private ICoroutineRunner _coroutineRunner;
        
        public SceneLoader(ICoroutineRunner coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }

        public void LoadScene(string sceneName, UnityAction onLoaded = null)
        {
            _coroutineRunner.StartCoroutine(LoadSceneAsync(sceneName, onLoaded));
        }

        private IEnumerator LoadSceneAsync(string sceneName, UnityAction onLoaded = null)
        {
            AsyncOperation asyncAwait = SceneManager.LoadSceneAsync(sceneName);
            
            yield return asyncAwait.isDone;
            
            onLoaded?.Invoke();
        }
    }
}