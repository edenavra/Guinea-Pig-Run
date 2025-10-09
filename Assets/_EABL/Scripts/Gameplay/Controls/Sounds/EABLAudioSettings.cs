using System;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Sounds
{
    // ScriptableObject that stores all game audio configurations.
    [CreateAssetMenu(fileName = "AudioSettings", menuName = "Configs/AudioSettings")]
    public class EABLAudioSettings : ScriptableObject
    {
        public EABLAudioConfig[] audioConfigs;
    }

    [Serializable]
    public class EABLAudioConfig
    {
        public string name;
        public AudioClip clip;
        public float volume = 1f;
        public bool loop = false;
    }
}