using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;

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
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                EABLDebug.Log("Player is dead");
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
    }
}
