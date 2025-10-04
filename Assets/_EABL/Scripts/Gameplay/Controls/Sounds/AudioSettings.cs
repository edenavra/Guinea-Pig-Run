using System;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Sounds
{
    [CreateAssetMenu(fileName = "AudioSettings", menuName = "Configs/AudioSettings")]
    public class AudioSettings : ScriptableObject
    {
        public AudioConfig[] audioConfigs;
    }

    [Serializable]
    public class AudioConfig
    {
        public string name;
        public AudioClip clip;
        public float volume = 1f;
        public bool loop = false;
    }
}