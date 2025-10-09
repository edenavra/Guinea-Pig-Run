using System.Collections.Generic;
using _EABL.Scripts.Gameplay.Controls.Sounds;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Core.Managers
{
    // Manages playback of all in-game sounds and music.
    // Uses AudioConfigs from a ScriptableObject for easy setup.
    public class EABLSoundManager
    {
        private EABLAudioSettings _settings;
        private readonly List<EABLAudioSourceWrapper> _activeWrappers = new();
        private Dictionary<string, EABLAudioConfig> _configs;

        public void Init()
        {
            _settings = Resources.Load<EABLAudioSettings>("AudioSettings");
            if (_settings == null)
            {
                EABLDebug.LogError("[SoundManager] Missing AudioSettings file!");
                return;
            }

            _configs = new Dictionary<string, EABLAudioConfig>();
            foreach (var raw in _settings.audioConfigs)
            {
                if (raw == null) continue;
                var key = (raw.name ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(key) || _configs.ContainsKey(key)) continue;
                _configs.Add(key, raw);
            }

            if (_configs.Count == 0)
                EABLDebug.LogWarning("[SoundManager] No audio configs found.");
            else
                EABLDebug.Log($"[SoundManager] Loaded {_configs.Count} sounds.");
        }

        // Plays a sound by name at a given position.
        public void PlaySound(string audioName, Transform spawnTransform, float customVolume = -1f)
        {
            if (!_configs.TryGetValue(audioName, out var config))
            {
                EABLDebug.LogError($"[SoundManager] No config found for {audioName}");
                return;
            }

            var wrapper = EABLCoreManager.Instance.SpawnManager.GenericPool.Get<EABLAudioSourceWrapper>("AudioSourceWrapper");
            if (wrapper == null)
            {
                EABLDebug.LogError("[SoundManager] Failed to get AudioSourceWrapper from pool!");
                return;
            }

            wrapper.transform.position = spawnTransform ? spawnTransform.position : Vector3.zero;
            float finalVolume = customVolume >= 0f ? customVolume : config.volume;
            wrapper.Play(config.clip, finalVolume, config.loop);

            if (!_activeWrappers.Contains(wrapper))
                _activeWrappers.Add(wrapper);
        }

        // Returns a finished sound back to the pool.
        public void ReturnSound(EABLAudioSourceWrapper wrapper)
        {
            if (wrapper == null) return;
            if (_activeWrappers.Contains(wrapper))
                _activeWrappers.Remove(wrapper);

            EABLCoreManager.Instance.SpawnManager.GenericPool.Return("AudioSourceWrapper", wrapper);
        }

        // Stops all currently playing sounds.
        public void StopAllSounds()
        {
            for (int i = _activeWrappers.Count - 1; i >= 0; i--)
            {
                var w = _activeWrappers[i];
                if (w != null)
                {
                    w.Reset();
                    EABLCoreManager.Instance.SpawnManager.GenericPool.Return("AudioSourceWrapper", w);
                }
            }
            _activeWrappers.Clear();
        }
    }
}
