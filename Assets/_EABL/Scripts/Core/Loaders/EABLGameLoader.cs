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
            EnsureGlobalAudioListener();
            
            EABLCoreManager coreManager = new EABLCoreManager();
    
            coreManager.LoadManagers(() =>
            {
                EABLDebug.Log("Managers loaded. Continue to gameplay.");
                StartCoroutine(LoadNextSceneAsync());
            });
        }
        private void TryCreateEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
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
        
        private void EnsureGlobalAudioListener()
        {
            if (FindFirstObjectByType<AudioListener>() != null)
                return;

            var prefab = Resources.Load<GameObject>("GlobalAudio");
            if (prefab == null)
            {
                Debug.LogError("GlobalAudio prefab not found in Resources/System/");
                return;
            }

            GameObject ga = Instantiate(prefab);
            ga.name = "GlobalAudio";
            DontDestroyOnLoad(ga);
            ga.SetActive(true);
        }
        
        private IEnumerator LoadNextSceneAsync()
        {
            yield return null;
            
            string gameScenePath = SceneUtility.GetScenePathByBuildIndex(SceneManager.GetActiveScene().buildIndex + 1);
            string gameSceneName = System.IO.Path.GetFileNameWithoutExtension(gameScenePath);
            
            var operation = SceneManager.LoadSceneAsync(gameSceneName, LoadSceneMode.Additive);
            operation.allowSceneActivation = false;
            
            yield return UpdateLoadingBarUntil(operation, 0.9f);

            if (loadingBar != null)
            {
                while (loadingBar.value < 0.99f)
                {
                    loadingBar.value = Mathf.MoveTowards(loadingBar.value, 1f, fillSpeed * Time.deltaTime);
                    yield return null;
                }
            }

            operation.allowSceneActivation = true;
            yield return new WaitUntil(() => operation.isDone);

            SceneManager.SetActiveScene(SceneManager.GetSceneByName(gameSceneName));

            var config = Resources.Load<LevelConfig>("LevelConfig1");
            Manager.SpawnManager.SpawnInitialLevel(config, SceneManager.GetSceneByName(gameSceneName), true);

            SceneManager.UnloadSceneAsync("Loading");
        }
        
        private IEnumerator UpdateLoadingBarUntil(AsyncOperation operation, float maxProgress)
        {
            while (operation.progress < maxProgress)
            {
                float target = Mathf.Clamp01(operation.progress / maxProgress);

                if (loadingBar != null)
                    loadingBar.value = Mathf.MoveTowards(loadingBar.value, target, fillSpeed * Time.deltaTime);

                yield return null;
            }
        }
    }
}