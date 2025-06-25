using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using UnityEngine.SceneManagement;

namespace _EABL.Scripts.Core.Loaders
{
    public class EABLGameLoader : EABLBaseMono
    {
        private void Awake()
        {
            new EABLCoreManager();
            LoadNextScene();
        }

        private void LoadNextScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}