using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    // Handles player shooting and ammo logic.
    public class EABLPlayerGun : EABLBaseGun
    {
        private EABLPlayer _player;
        [SerializeField] private int hayAmmo = 10;

        public void Init(EABLPlayer player)
        {
            _player = player;
        }

        public void AddHay(int amount)
        {
            hayAmmo += amount;
        }

        protected override bool CanShoot()
        {
            return hayAmmo > 0 && _player.IsStatic &&
                   (_player.gameObject.GetComponentInChildren<EABLPlayerHitBox>().GetHealth().GetHP() > 0);
        }

        protected override void OnAfterFire()
        {
            hayAmmo--;
        }

        protected override Transform GetTarget()
        {
            var enemy = Manager.SpawnManager.EnemyProvider.GetNearestEnemy(transform.position);
            if (enemy != null) return enemy;

            EABLDebug.LogWarning($"{name}: No enemy found to shoot at.");
            return null;
        }
    }
}