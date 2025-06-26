using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using EABL.Core;
using UnityEngine.SceneManagement;

namespace _EABL.Scripts.Core.Loaders
{
    public class EABLGameLoader : EABLBaseMono
    {
        private void Awake()
        {
            EABLCoreManager coreManager = new();
        
            coreManager.LoadManagers(() =>
            {
                EABLDebug.Log("Managers loaded. Continue to gameplay.");
            
                LoadNextScene();
            });
        }

        private void LoadNextScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}