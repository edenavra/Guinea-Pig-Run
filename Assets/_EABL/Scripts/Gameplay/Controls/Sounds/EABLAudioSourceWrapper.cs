using _EABL.Scripts.Core.BaseMono;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Sounds
{
    [RequireComponent(typeof(AudioSource))]
    public class EABLAudioSourceWrapper : EABLBaseMono
    {
        private AudioSource _audioSource;
        private bool _isPlaying;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            if (_isPlaying && !_audioSource.isPlaying && !_audioSource.loop)
            {
                _isPlaying = false;
                Manager.SoundManager.ReturnSound(this);
            }
        }

        public void Play(AudioClip clip, float volume, bool loop)
        {
            _audioSource.clip = clip;
            _audioSource.volume = volume;
            _audioSource.loop = loop;
            _audioSource.Play();
            _isPlaying = true;
        }

        public void Reset()
        {
            if(_audioSource == null)
                return;
            if (_audioSource.isPlaying)
                _audioSource.Stop();

            _audioSource.clip = null;
            _audioSource.volume = 1f;
            _audioSource.loop = false;
            _isPlaying = false;
        }
    }
}