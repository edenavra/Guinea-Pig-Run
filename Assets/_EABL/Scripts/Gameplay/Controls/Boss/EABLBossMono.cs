using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBossMono : MonoBehaviour
    {
        private EABLBossController _controller;

        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform barnTransform;

        private void Start()
        {
            _controller = new EABLBossController(playerTransform, barnTransform.position, this);
        }

        private void Update()
        {
            _controller.Tick(Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("HayProjectile"))
            {
                _controller.TakeDamage(10);
                Destroy(other.gameObject);
            }
        }
    }
}