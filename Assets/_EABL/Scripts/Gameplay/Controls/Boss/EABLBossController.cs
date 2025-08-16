using System;
using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.Health;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossController : EABLBaseMono
    {
        private IEABLBossPhase _currentPhase;
        private readonly EABLHealth _health;
        private readonly Transform _player;
        private readonly Vector3 _barnLocation;

        // מצבים (אפשר גם לייצר אותם דינאמית אם רוצים)
        private EABLBossPhaseOne _phaseOne;
        private EABLBossPhaseTwo _phaseTwo;
        private EABLBossPhaseThree _phaseThree;

        private readonly MonoBehaviour _context; // עבור StartCoroutine במידת הצורך

        public EABLBossController(Transform player, Vector3 barnPosition, MonoBehaviour context)
        {
            _player = player;
            _barnLocation = barnPosition;
            _context = context;

            _health = new EABLHealth();
            _health.InitializeHealth(100);

            _health.AddHPAction(70, new EABLHealthAction(() => SwitchPhase(2)));
            _health.AddHPAction(30, new EABLHealthAction(() => SwitchPhase(3)));
            _health.OnDeathAction += HandleDeath;

            SwitchPhase(1);
        }

        public void Tick(float deltaTime)
        {
            _currentPhase?.Tick(deltaTime);
        }

        public void TakeDamage(float damage)
        {
            _health.ReduceLife(damage);
        }

        private void SwitchPhase(int phaseNumber)
        {
            switch (phaseNumber)
            {
                case 1:
                    _phaseOne = new EABLBossPhaseOne(ShootCarrot);
                    _currentPhase = _phaseOne;
                    break;
                case 2:
                    _phaseTwo = new EABLBossPhaseTwo(WalkToBarn, OpenBarn, SpawnAnimals);
                    _currentPhase = _phaseTwo;
                    break;
                case 3:
                    _phaseThree = new EABLBossPhaseThree(FollowPlayer);
                    _currentPhase = _phaseThree;
                    break;
            }
        }

        private void ShootCarrot()
        {
            var carrot = Manager.SpawnManager.GenericPool.Get<EABLCarrotProjectile>("CarrotProjectile");
            if (carrot == null) return;

            carrot.transform.position = _context.transform.position;
            carrot.Setup(EABLProjectileType.Carrot);
            carrot.FlyTowardsEnemy(_player);
        }

        private void WalkToBarn()
        {
            // פשוט מקפיץ לשם לצורך הדוגמה, אפשר להחליף באנימציה/ניווט
            _context.transform.position = _barnLocation;
        }

        private void OpenBarn()
        {
            // כאן אפשר להפעיל אנימציה של פתיחת דלת בעתיד
            Debug.Log("Barn opened!");
        }

        private void SpawnAnimals()
        {
            for (int i = 0; i < 3; i++)
            {
                var animal = Manager.SpawnManager.GenericPool.Get<EABLAnimalEnemy>("AnimalEnemy");
                if (animal == null) continue;

                animal.transform.position = _barnLocation + UnityEngine.Random.insideUnitSphere;
                animal.Activate();
            }
        }

        private void FollowPlayer()
        {
            // TODO: integrate A* pathfinding here
            Vector2 dir = (_player.position - _context.transform.position).normalized;
            _context.transform.position += (Vector3)(dir * 2f * Time.deltaTime);
            _context.transform.up = dir;
        }

        private void HandleDeath()
        {
            Debug.Log("Boss defeated!");
            // TODO: Play crying animation or end game
        }

        public EABLHealth GetHealth() => _health;
    }
}
