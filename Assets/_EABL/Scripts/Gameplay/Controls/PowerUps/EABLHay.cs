using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;
using UnityEngine.VFX;

namespace _EABL.Scripts.Gameplay.Controls.PowerUps
{
    // Power-up that restores ammo when the player stands inside it.
    // Also triggers a VFX Graph effect while active.
    public class EABLHay : EABLBaseMono
    {
        [SerializeField] private float hayCooldown = 0.2f;

        private float _hayTimer = 0f;
        private bool _playerInside = false;
        private EABLPlayerGun _playerGun;
        private VisualEffect _effect;

        private void Awake()
        {
            _effect = GetComponentInChildren<VisualEffect>();
        }

        private void Update()
        {
            if (_playerInside && _playerGun != null)
            {
                _hayTimer += Time.deltaTime;

                if (_hayTimer >= hayCooldown)
                {
                    _playerGun.AddHay(1);
                    _hayTimer = 0f;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent(out EABLPlayerGun gun))
            {
                _effect?.SendEvent("OnPlay");
                _playerGun = gun;
                _playerInside = true;
                _hayTimer = 0f;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInside = false;
            _playerGun = null;
            _hayTimer = 0f;
        }
    }
}