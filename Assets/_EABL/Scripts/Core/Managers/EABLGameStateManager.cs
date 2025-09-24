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
            Manager.EventManager.InvokeEvent(EABLEventName.OnGameOver, null);
        }

        private void OnBossDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.Victory;
            Manager.EventManager.InvokeEvent(EABLEventName.OnVictory, null);
        }

        public void RestartGame()
        {
            Manager.EventManager.InvokeEvent(EABLEventName.OnGameReset, null);
            
            CurrentState = EABLGameState.Loading;

            SceneManager.LoadScene("Loading");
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