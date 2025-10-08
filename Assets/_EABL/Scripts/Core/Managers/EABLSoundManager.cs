using System.Collections.Generic;
using _EABL.Scripts.Core.Audio;
using _EABL.Scripts.Gameplay.Controls.Sounds;
using EABL.Core;
using UnityEngine;
using AudioSettings = _EABL.Scripts.Gameplay.Controls.Sounds.AudioSettings;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLSoundManager
    {
        private AudioSettings _settings;
        private readonly List<AudioSourceWrapper> _activeWrappers = new();
        private Dictionary<string, AudioConfig> _configs;

        public void Init()
        {
            if (_settings == null)
            {
                _settings = Resources.Load<AudioSettings>("AudioSettings");
                if (_settings == null)
                {
                    EABLDebug.LogError("[SoundManager] AudioSettings is missing and not found in Resources/Audio/AudioSettings_Global");
                    return;
                }
            }
            _configs = new Dictionary<string, AudioConfig>();
            if (_settings != null && _settings.audioConfigs != null)
            {
                foreach (var raw in _settings.audioConfigs)
                {
                    if (raw == null) continue;

                    var key = (raw.name ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(key))
                        continue;

                    if (!_configs.ContainsKey(key))
                        _configs.Add(key, raw);
                }
            }
            if (_configs.Count == 0)
            {
                EABLDebug.LogWarning("[SoundManager] No AudioConfigs found in settings.");
            }
            else
            {
                var keys = string.Join(", ", _configs.Keys);
                EABLDebug.Log($"[SoundManager] Loaded { _configs.Count } audio entries: { keys }");
            }
        }

        public void PlaySound(string audioName, Transform spawnTransform, float customVolume = -1f)
        {
            if (!_configs.TryGetValue(audioName, out var config))
            {
                EABLDebug.LogError($"[SoundManager] No config found for {audioName}");
                return;
            }

            var wrapper =  EABLCoreManager.Instance.SpawnManager.GenericPool.Get<_EABL.Scripts.Core.Audio.AudioSourceWrapper>("AudioSourceWrapper");
            if (wrapper == null)
            {
                EABLDebug.LogError("[SoundManager] Failed to get AudioSourceWrapper from pool!");
                return;
            }
            if (spawnTransform == null)
            {
                wrapper.transform.position = Vector3.zero;
            }
            else
            {
                wrapper.transform.position = spawnTransform.position;
            }
            float finalVolume = customVolume >= 0f ? customVolume : config.volume;
            wrapper.Play(config.clip, finalVolume, config.loop);
            
            if (!_activeWrappers.Contains(wrapper))
                _activeWrappers.Add(wrapper);
        }

        public void ReturnSound(AudioSourceWrapper wrapper)
        {
            if (wrapper == null) return;

            if (_activeWrappers.Contains(wrapper))
                _activeWrappers.Remove(wrapper);
            EABLCoreManager.Instance.SpawnManager.GenericPool.Return("AudioSourceWrapper", wrapper);
        }
        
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