using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;
using UnityEngine.VFX;

namespace _EABL.Scripts.Gameplay.Controls.PowerUps
{
    public class EABLHay : EABLBaseMono
    {
        public float hayCooldown = 0.2f; 
        private float hayTimer = 0f;
        private bool playerInside = false;
        private EABLPlayerGun player;
        private void Update()
        {
            if (playerInside && player != null)
            {
                hayTimer += Time.deltaTime;

                if (hayTimer >= hayCooldown)
                {
                    player.AddHay(1);
                    hayTimer = 0f;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") && collision.TryGetComponent(out EABLPlayerGun p))
            {
                GetComponentInChildren<VisualEffect>().SendEvent("OnPlay");
                player = p;
                playerInside = true;
                hayTimer = 0f;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                playerInside = false;
                player = null;
                hayTimer = 0f;
            }
        }
    }
    
}