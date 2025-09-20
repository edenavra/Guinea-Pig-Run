using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using EABL.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _EABL.Scripts.Core.Loaders
{
    public class EABLGameLoader : EABLBaseMono
    {
        [SerializeField] private Slider loadingBar;
        /*private void Awake()
        {
            EABLCoreManager coreManager = new();
        
            coreManager.LoadManagers(() =>
            {
                EABLDebug.Log("Managers loaded. Continue to gameplay.");
                StartCoroutine(LoadNextSceneAsync());
                //LoadNextScene();
            });
        }*/
        private void Start()
        {
            EABLCoreManager coreManager = new();
    
            coreManager.LoadManagers(() =>
            {
                EABLDebug.Log("Managers loaded. Continue to gameplay.");
                StartCoroutine(LoadNextSceneAsync());
            });
        }


        /*private void LoadNextScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }*/
        private IEnumerator LoadNextSceneAsync()
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
            operation.allowSceneActivation = false;

            while (!operation.isDone)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f);
                
                if (loadingBar != null)
                    loadingBar.value = progress;

                if (operation.progress >= 0.9f)
                {
                    operation.allowSceneActivation = true;
                }

                yield return null;
            }
        }
    }
}