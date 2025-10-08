using System;
using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using EABL.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _EABL.Scripts.Core.Loaders
{
    public class EABLGameLoader : EABLBaseMono
    {
        [SerializeField] private Slider loadingBar;
        [SerializeField] private float fillSpeed = 2f;

        private void Start()
        {
            TryCreateEventSystem();
            
            EABLCoreManager coreManager = new();
    
            coreManager.LoadManagers(() =>
            {
                EABLDebug.Log("Managers loaded. Continue to gameplay.");
                StartCoroutine(LoadWithDelay());
            });
        }
        [Obsolete("Obsolete")]
        private void TryCreateEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
                return;

            var prefab = Resources.Load<GameObject>("EventSystem");
            if (prefab == null)
            {
                Debug.LogError("EventSystem prefab not found in Resources/UI/EventSystem");
                return;
            }

            GameObject es = Instantiate(prefab);
            es.name = "GlobalEventSystem"; 
            DontDestroyOnLoad(es);
            es.SetActive(true); 
        }
        private IEnumerator LoadWithDelay()
        {
            yield return null; 
            yield return StartCoroutine(LoadNextSceneAsync());
        }
        private IEnumerator LoadNextSceneAsync()
        {
            string gameSceneName = SceneUtility.GetScenePathByBuildIndex(SceneManager.GetActiveScene().buildIndex + 1);
            gameSceneName = System.IO.Path.GetFileNameWithoutExtension(gameSceneName);

            var operation = SceneManager.LoadSceneAsync(gameSceneName, LoadSceneMode.Additive);
            operation.allowSceneActivation = false;
            
            float targetProgress = 0f;

            while (operation.progress < 0.9f)
            {
                targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

                if (loadingBar != null)
                    loadingBar.value = Mathf.MoveTowards(loadingBar.value, targetProgress, fillSpeed * Time.deltaTime);

                yield return null;
            }
            
            targetProgress = 1f;
            while (loadingBar != null && loadingBar.value < 0.99f)
            {
                loadingBar.value = Mathf.MoveTowards(loadingBar.value, targetProgress, fillSpeed * Time.deltaTime);
                yield return null;
            }

            operation.allowSceneActivation = true;
            yield return new WaitUntil(() => operation.isDone);

            var gameScene = SceneManager.GetSceneByName(gameSceneName);
            SceneManager.SetActiveScene(gameScene);

            var config = Resources.Load<LevelConfig>("LevelConfig1");
            Manager.SpawnManager.SpawnInitialLevel(config, gameScene, true);

            SceneManager.UnloadSceneAsync("Loading");
        }


    }
}