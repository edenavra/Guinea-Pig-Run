using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;
using DG.Tweening;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerHitBox : EABLHealthHandlerBase
    {
        [Header("Settings")]
        private readonly int _initialHealth = 100;
        
        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string facingParam = "Facing";
        
        [Header("Filter (optional)")]
        [SerializeField] private LayerMask allowedSourceLayers;
        [SerializeField] private string[] allowedSourceTags;
        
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

            if (animator == null)
                EABLDebug.LogWarning("EABLPlayerHitBox: Animator not found. Hit animation won't play.");
        }
        
        protected override void InitializeHealth()
        {
            Health.InitializeHealth(_initialHealth);
            _hitHash = Animator.StringToHash(hitTrigger);
            _facingHash = Animator.StringToHash(facingParam);
    
            Health.OnDamageAction += (amount, currentHp) =>
            {
                if (amount > 0f)
                {
                    TryTriggerHit();
                    Manager.SoundManager.PlaySound("PlayerHit", transform);
                    EABLDebug.Log($"Player took {amount} damage, current HP: {currentHp}");
                }
            };

            Health.OnDeathAction += () =>
            {
                PlayDeathAnimation();
            };
        }

        private void TryTriggerHit()
        {
            if (!animator) return;
            
            animator.SetBool(IsHitLocked, true);
            
            if (_facingHash != -1 && HasParameter(animator, _facingHash))
            {
                int currentFacing = animator.GetInteger(_facingHash);
                animator.SetInteger(_facingHash, currentFacing);
                EABLDebug.Log($"Triggering Hit animation! Facing: {currentFacing}");
            }

            animator.SetTrigger(_hitHash);
        }

        public void OnHitAnimationEnd()
        {
            if (!animator) return;
            animator.SetBool(IsHitLocked, false);
            if (_player != null)
            {
               _player.ForceShowCurrentModel();
            }
        }
        private bool HasParameter(Animator anim, int hash)
        {
            foreach (var param in anim.parameters)
            {
                if (param.nameHash == hash)
                    return true;
            }
            return false;
        }
        
        private void PlayDeathAnimation()
        {
            if (_player == null || _player.transform == null) return;
            if (Manager?.SpawnManager.EnemyProvider?.BossTransform == null) return;

            Transform boss = Manager.SpawnManager.EnemyProvider.BossTransform;

            _player.IsHitLocked = true;
            _player.enabled = false;
            var component = _player.GetComponent<Rigidbody2D>();
            if (component != null) component.simulated = false;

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
                            EABLDebug.Log("Player is dead");
                        });
                });
        }

    }
}
