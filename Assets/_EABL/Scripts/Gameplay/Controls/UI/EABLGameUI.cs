using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.UI
{
    public class EABLGameUI : EABLBaseMono
    {
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;

        private void Start()
        {
            Manager.EventManager.AddListener(EABLEventName.OnPlayerDeath, OnPlayerDeath);
            Manager.EventManager.AddListener(EABLEventName.OnBossDeath, OnBossDeath);
        }

        private void OnPlayerDeath(object obj)
        {
            gameOverPanel.SetActive(true);
        }

        private void OnBossDeath(object obj)
        {
            victoryPanel.SetActive(true);
        }

        public void OnPlayAgainPressed()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Loading");
        }
    }

}