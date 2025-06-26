using _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerGun : EABLBaseGun
    {
        private EABLPlayer _player;
        [SerializeField] private int hayAmmo = 10;
        [SerializeField] private EABLEnemiesProvider _provider; //todo:maybe pass trough manager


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

            return null;
        }
        
        public void Init(EABLPlayer player)
        {
            _player = player;
        }
    }
}