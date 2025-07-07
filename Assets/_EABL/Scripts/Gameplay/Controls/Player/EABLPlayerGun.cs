using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Providers;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerGun : EABLBaseGun
    {
        private EABLPlayer _player;
        [SerializeField] private int hayAmmo = 10;

        public void AddHay(int amount)
        {
            hayAmmo += amount;
        }
        protected override bool CanShoot()
        {
            return hayAmmo > 0 && _player.IsStatic;
        }
        protected override void OnAfterFire()
        {
            hayAmmo--;
        }
        protected override Transform GetTarget()
        {
            var enemy = Manager.SpawmManager.EnemyProvider.GetNearestEnemy(transform.position);
            //var enemy = _provider.GetNearestEnemy(transform.position);
            if (enemy != null)
            {
                return enemy;
            }
            else
            {
                EABLDebug.LogWarning($"{name}: No enemy found to shoot at.");
            }

            return null;
        }
        
        public void Init(EABLPlayer player)
        {
            _player = player;
        }
    }
}