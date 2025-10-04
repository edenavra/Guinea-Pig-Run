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
            Manager.SoundManager.PlaySound("Background", this.transform);
        }
        
        private void OnEnable()
        {
            Manager.EventManager.AddListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
            Manager.EventManager.AddListener(EABLEventName.OnBossDeath, OnBossDied);
        }
        private void OnDisable()
        {
            if (Manager?.EventManager == null) return;
            Manager.EventManager.RemoveListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
            Manager.EventManager.RemoveListener(EABLEventName.OnBossDeath, OnBossDied);
        }

        private void OnPlayerDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.GameOver;
            Manager.EventManager.InvokeEvent(EABLEventName.OnGameOver, null);
            Time.timeScale = 0f;
            Manager.SoundManager.StopAllSounds();
            Manager.SoundManager.PlaySound("PlayerDie", this.transform);
            Manager.SoundManager.PlaySound("Lose", this.transform);
            EABLDebug.Log("Game Over");
        }

        private void OnBossDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.Victory;
            Manager.EventManager.InvokeEvent(EABLEventName.OnVictory, null);
            Time.timeScale = 0f;
            Manager.SoundManager.StopAllSounds();
            Manager.SoundManager.PlaySound("BossDie", this.transform);
            Manager.SoundManager.PlaySound("Win", this.transform);
            EABLDebug.Log("Victory!");
        }

        public void RestartGame()
        {
            Manager.EventManager.InvokeEvent(EABLEventName.OnGameReset, null);
            Time.timeScale = 1f;
            CurrentState = EABLGameState.Loading; 
            Manager.SoundManager.StopAllSounds();
            Manager.SoundManager.PlaySound("Background", this.transform);
                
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