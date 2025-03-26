using System.Collections.Generic;
using Boss.Core;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossProjectilePool: BossBaseMono
    {
        public GameObject bulletPrefab;
        public int poolSize = 10;
    
        private Queue<GameObject> bulletQueue = new Queue<GameObject>();

        void Start()
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject bullet = Instantiate(bulletPrefab);
                bullet.SetActive(false);
                bulletQueue.Enqueue(bullet);
            }
        }

        public GameObject GetBullet()
        {
            if (bulletQueue.Count > 0)
            {
                GameObject bullet = bulletQueue.Dequeue();
                bullet.SetActive(true);
                return bullet;
            }
            else
            {
                GameObject newBullet = Instantiate(bulletPrefab);
                return newBullet;
            }
        }

        public void ReturnBullet(GameObject bullet)
        {
            bullet.SetActive(false);
            bulletQueue.Enqueue(bullet);
        }
    }
}