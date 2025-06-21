using System;
using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using Boss.Gameplay.Controls;
using Boss.Gameplay.Providers;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.Player
{
    public class BossPlayerGun : BossBaseGun
    {
        private BossPlayer _player;
        [SerializeField] private int hayAmmo = 10;
        [SerializeField] private BossEnemiesProvider _provider; //todo:maybe pass trough manager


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
            var enemy = BossEnemiesProvider.Instance.GetNearestEnemy(transform.position);
            //var enemy = _provider.GetNearestEnemy(transform.position);
            if (enemy != null)
            {
                return enemy;
            }

            return null;
        }
        
        public void Init(BossPlayer player)
        {
            _player = player;
        }
    }
}