using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using EABL.Core;

namespace _EABL.Scripts.Core.Managers
{
    // Controls the overall game state (Playing, GameOver, Victory, etc.)
    // Handles win/lose transitions, restarts, and sound logic.
    public class EABLGameStateManager : IDisposable
    {
        private EABLGameState CurrentState { get; set; }
        private Transform _soundTransform;

        public void Init(Transform soundTransform)
        {
            CurrentState = EABLGameState.Playing;
            _soundTransform = soundTransform;

            EABLCoreManager.Instance.EventManager.AddListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
            EABLCoreManager.Instance.EventManager.AddListener(EABLEventName.OnBossDeath, OnBossDied);
            EABLCoreManager.Instance.SoundManager.PlaySound("Background", _soundTransform);
        }

        public void Dispose()
        {
            EABLCoreManager.Instance.EventManager.RemoveListener(EABLEventName.OnPlayerDeath, OnPlayerDied);
            EABLCoreManager.Instance.EventManager.RemoveListener(EABLEventName.OnBossDeath, OnBossDied);
        }

        // Called when the player dies – triggers Game Over.
        private void OnPlayerDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.GameOver;
            EABLCoreManager.Instance.EventManager.InvokeEvent(EABLEventName.OnGameOver, null);
            Time.timeScale = 0f;
            EABLCoreManager.Instance.SoundManager.StopAllSounds();
            EABLCoreManager.Instance.SoundManager.PlaySound("PlayerDie", _soundTransform);
            EABLCoreManager.Instance.SoundManager.PlaySound("Lose", _soundTransform);
            EABLDebug.Log("Game Over");
        }

        // Called when the boss dies – triggers Victory.
        private void OnBossDied(object obj)
        {
            if (CurrentState != EABLGameState.Playing) return;

            CurrentState = EABLGameState.Victory;
            EABLCoreManager.Instance.EventManager.InvokeEvent(EABLEventName.OnVictory, null);
            Time.timeScale = 0f;
            EABLCoreManager.Instance.SoundManager.StopAllSounds();
            EABLCoreManager.Instance.SoundManager.PlaySound("BossDie", _soundTransform);
            EABLCoreManager.Instance.SoundManager.PlaySound("Win", _soundTransform);
            EABLDebug.Log("Victory!");
        }

        // Restarts the game and reloads the loading scene.
        public void RestartGame()
        {
            EABLCoreManager.Instance.EventManager.InvokeEvent(EABLEventName.OnGameReset, null);
            Time.timeScale = 1f;
            CurrentState = EABLGameState.Loading; 
            EABLCoreManager.Instance.SoundManager.StopAllSounds();
            EABLCoreManager.Instance.SoundManager.PlaySound("Background", _soundTransform);
            SceneManager.LoadScene("Loading");
        }
    }

    // Enum for the different game states.
    public enum EABLGameState
    {
        None,
        Loading,
        Playing,
        GameOver,
        Victory
    }
}
