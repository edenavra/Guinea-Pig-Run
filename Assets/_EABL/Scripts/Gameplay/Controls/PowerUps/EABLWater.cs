using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;
using UnityEngine.VFX;

namespace _EABL.Scripts.Gameplay.Controls.PowerUps
{
    public class EABLWater : EABLBaseMono
    {
        [SerializeField] private float boostFactor = 1.5f; 
        [SerializeField] private float boostDuration = 3f; 

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") && collision.TryGetComponent(out EABLPlayer player))
            {
                GetComponentInChildren<VisualEffect>().SendEvent("OnPlay");
                player.BoostSpeed(boostFactor, boostDuration);
            }
        }
    }
}