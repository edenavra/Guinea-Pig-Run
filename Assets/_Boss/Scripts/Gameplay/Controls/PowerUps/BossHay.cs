using _Boss.Scripts.Gameplay.Controls.Player;
using Boss.Core;
using Unity.VisualScripting;
using UnityEngine;
namespace _Boss.Scripts.Gameplay.Controls.PowerUps
{
    public class BossHay : BossBaseMono
    {
        public float hayCooldown = 0.2f; 
        private float hayTimer = 0f;
        private bool playerInside = false;
        private BossPlayerGun player;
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
            if (collision.CompareTag("Player") && collision.TryGetComponent(out BossPlayerGun p))
            {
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