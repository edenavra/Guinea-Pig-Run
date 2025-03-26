using Boss.Core.Managers;
using UnityEngine.SceneManagement;

namespace Boss.Core
{
    public class BossGameLoader : BossBaseMono
    {
        private void Awake()
        {
            new BossCoreManager();
            LoadNextScene();
        }

        private void LoadNextScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}