using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLGameStateManager : EABLBaseMono
    {
        public EABLGameState CurrentState { get; private set; }

        private void Start()
        {
            CurrentState = EABLGameState.Playing;
            Manager.EventManager.AddListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
        }

        private void OnPlayerDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.GameOver;
            ShowGameOverUI();
        }

        private void ShowGameOverUI()
        {
            //todo: add canvas to scene
            var gameOverCanvas = GameObject.Find("GameOverCanvas");
            if (gameOverCanvas != null)
            {
                gameOverCanvas.SetActive(true);
            }
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ExitToMainMenu()
        {
            SceneManager.LoadScene(0); // נניח שהסצנה הראשית היא 0
        }
    }
    
    public enum EABLGameState
    {
        None,
        Loading,
        Playing,
        GameOver,
        Victory
    }

}

