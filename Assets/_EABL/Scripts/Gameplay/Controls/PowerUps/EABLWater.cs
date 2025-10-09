using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;
using UnityEngine.VFX;

namespace _EABL.Scripts.Gameplay.Controls.PowerUps
{
    // Power-up that temporarily increases player speed.
    // Triggers a water splash VFX on activation.
    public class EABLWater : EABLBaseMono
    {
        [SerializeField] private float boostFactor = 1.5f;
        [SerializeField] private float boostDuration = 3f;
        private VisualEffect _effect;

        private void Awake()
        {
            _effect = GetComponentInChildren<VisualEffect>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent(out EABLPlayer player))
            {
                _effect?.SendEvent("OnPlay");
                player.BoostSpeed(boostFactor, boostDuration);
            }
        }
    }
}