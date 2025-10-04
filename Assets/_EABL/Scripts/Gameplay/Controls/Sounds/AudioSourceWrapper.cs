using _EABL.Scripts.Core.BaseMono;
using UnityEngine;

namespace _EABL.Scripts.Core.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioSourceWrapper : EABLBaseMono
    {
        private AudioSource audioSource;
        private bool isPlaying;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            if (isPlaying && !audioSource.isPlaying && !audioSource.loop)
            {
                isPlaying = false;
                Manager.SoundManager.ReturnSound(this);
            }
        }

        public void Play(AudioClip clip, float volume, bool loop)
        {
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.loop = loop;
            audioSource.Play();
            isPlaying = true;
        }

        public void Reset()
        {
            if(audioSource == null)
                return;
            if (audioSource.isPlaying)
                audioSource.Stop();

            audioSource.clip = null;
            audioSource.volume = 1f;
            audioSource.loop = false;
            isPlaying = false;
        }
    }
}