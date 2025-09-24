using _EABL.Scripts.Core.BaseMono;
using UnityEngine;
using UnityEngine.SceneManagement;
using EABL.Core;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLGameStateManager : EABLBaseMono
    {
        public EABLGameState CurrentState { get; private set; }

        private void Start()
        {
            CurrentState = EABLGameState.Playing;
            Manager.EventManager.AddListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
            Manager.EventManager.AddListener(EABLEventName.OnBossDeath, OnBossDied);
        }

        private void OnPlayerDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.GameOver;
            //ShowGameOverUI();
        }

        private void OnBossDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.Victory;
            //ShowVictoryUI();
        }

        private void ShowGameOverUI()
        {
            var gameOverCanvas = GameObject.Find("GameOverCanvas");
            if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        }

        private void ShowVictoryUI()
        {
            var victoryCanvas = GameObject.Find("VictoryCanvas");
            if (victoryCanvas != null) victoryCanvas.SetActive(true);
        }

        public void RestartGame()
        {
            Manager.EventManager.InvokeEvent(EABLEventName.OnGameReset, null);
            
            CurrentState = EABLGameState.Loading;

            SceneManager.LoadScene("Loading");
        }

        /*public void ExitToMainMenu()
        {
            Manager.SpawnManager.Reset();
            CurrentState = EABLGameState.Loading;

            SceneManager.LoadScene(0); 
        }*/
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