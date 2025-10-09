using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.UI
{
    // Controls the main in-game UI panels (Game Over, Victory).
    // Listens to events and activates UI accordingly.
    public class EABLGameUI : EABLBaseMono
    {
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;

        private void OnEnable()
        {
            Manager.EventManager.AddListener(EABLEventName.OnGameOver, OnPlayerDeath);
            Manager.EventManager.AddListener(EABLEventName.OnVictory, OnBossDeath);
            Manager.EventManager.AddListener(EABLEventName.OnGameReset, OnGameReset);
        }

        private void OnDisable()
        {
            Manager.EventManager.RemoveListener(EABLEventName.OnGameOver, OnPlayerDeath);
            Manager.EventManager.RemoveListener(EABLEventName.OnVictory, OnBossDeath);
            Manager.EventManager.RemoveListener(EABLEventName.OnGameReset, OnGameReset);
        }

        private void OnGameReset(object obj)
        {
            victoryPanel.SetActive(false);
            gameOverPanel.SetActive(false);
        }

        private void OnPlayerDeath(object obj)
        {
            gameOverPanel.SetActive(true);
            EABLDebug.Log("Game Over UI Activated");
        }

        private void OnBossDeath(object obj)
        {
            victoryPanel.SetActive(true);
            EABLDebug.Log("Victory UI Activated");
        }

        // Called when the player presses "Play Again" on the UI.
        public void OnPlayAgainPressed()
        {
            Manager.GameStateManager.RestartGame();
        }
    }
}