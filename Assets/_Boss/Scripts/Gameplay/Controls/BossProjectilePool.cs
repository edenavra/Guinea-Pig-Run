using System.Collections.Generic;
using Boss.Core;
using Unity.VisualScripting;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossProjectilePool: BossBaseMono
    {
        public BossBaseProjectile bulletPrefab;
        public int poolSize = 10;
    
        private Queue<BossBaseProjectile> bulletQueue = new Queue<BossBaseProjectile>();

        void Start()
        {
            for (int i = 0; i < poolSize; i++)
            {
                BossBaseProjectile bullet = Instantiate<BossBaseProjectile>(bulletPrefab);
                bullet.GameObject().SetActive(false);
                bulletQueue.Enqueue(bullet);
            }
        }

        public BossBaseProjectile GetBullet()
        {
            if (bulletQueue.Count > 0)
            {
                BossBaseProjectile bullet = bulletQueue.Dequeue();
                bullet.GameObject().SetActive(true);
                return bullet;
            }
            else
            {
                BossBaseProjectile newBullet = Instantiate(bulletPrefab);
                return newBullet;
            }
        }

        public void ReturnBullet(BossBaseProjectile bullet)
        {
            bullet.GameObject().SetActive(false);
            bulletQueue.Enqueue(bullet);
        }
    }
}