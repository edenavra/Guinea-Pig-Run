using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;
using DG.Tweening;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    // Handles player health, taking damage, and death animations.
    public class EABLPlayerHitBox : EABLHealthHandlerBase
    {
        private readonly int _initialHealth = 100;

        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string facingParam = "Facing";

        private static readonly int IsHitLocked = Animator.StringToHash("IsHitLocked");

        private int _hitHash;
        private int _facingHash;
        private EABLPlayer _player;

        protected override void Awake()
        {
            base.Awake();
            animator ??= GetComponentInParent<Animator>() ?? GetComponent<Animator>();
            _player = GetComponentInParent<EABLPlayer>();

            _hitHash = Animator.StringToHash(hitTrigger);
            _facingHash = Animator.StringToHash(facingParam);
        }

        protected override void InitializeHealth()
        {
            Health.InitializeHealth(_initialHealth);

            Health.OnDamageAction += (amount, currentHp) =>
            {
                if (amount > 0f)
                {
                    TryTriggerHit();
                    Manager.SoundManager.PlaySound("PlayerHit", transform);
                }
            };

            Health.OnDeathAction += PlayDeathAnimation;
        }

        private void TryTriggerHit()
        {
            if (!animator) return;

            animator.SetBool(IsHitLocked, true);
            animator.SetTrigger(_hitHash);
        }

        public void OnHitAnimationEnd()
        {
            if (!animator) return;
            animator.SetBool(IsHitLocked, false);
            _player?.ForceShowCurrentModel();
        }

        // Plays death animation using DOTween and triggers game over event.
        private void PlayDeathAnimation()
        {
            if (_player == null || Manager?.SpawnManager.EnemyProvider?.BossTransform == null) return;

            Transform boss = Manager.SpawnManager.EnemyProvider.BossTransform;
            _player.IsHitLocked = true;
            _player.enabled = false;

            var rb = _player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;

            _player.transform.DOJump(boss.position, 2f, 1, 1.2f)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    _player.transform.DOScale(Vector3.zero, 0.4f)
                        .SetEase(Ease.InBack)
                        .OnComplete(() =>
                        {
                            _player.gameObject.SetActive(false);
                            Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                        });
                });
        }
    }
}
