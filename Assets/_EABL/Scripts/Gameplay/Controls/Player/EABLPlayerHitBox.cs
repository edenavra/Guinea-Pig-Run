using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerHitBox : EABLHealthHandlerBase
    {
        private static readonly int IsHitLocked = Animator.StringToHash("IsHitLocked");

        [Header("Settings")]
        private int _initialHealth = 100;
        
        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string facingParam = "Facing";
        
        [Header("Filter (optional)")]
        [SerializeField] private LayerMask allowedSourceLayers;
        [SerializeField] private string[] allowedSourceTags;
        
        private int _hitHash;
        private int _facingHash;
        private EABLPlayer _player;

        protected override void Awake()
        {
            base.Awake();
            if (!animator)
            {
                animator = GetComponentInParent<Animator>();
                if (!animator)
                    animator = GetComponent<Animator>();
            }

            if (!animator)
            {
                EABLDebug.LogWarning("EABLPlayerHitBox: Animator not found. Hit animation won't play.");
                return;
            }
            
            _player = GetComponentInParent<EABLPlayer>();
            _hitHash = Animator.StringToHash(hitTrigger);
            _facingHash = Animator.StringToHash(facingParam);
        }


        /*private EABLHealth _health;
        
        private void Awake()
        {
            InitializeHP();
        }

        protected override void InitializeHealth()
        {
            throw new System.NotImplementedException();
        }

        private void InitializeHP()
        {
            _health = new EABLHealth();
            _health.OnDeathAction += () =>
            {
                //todo: Implement death logic here, e.g. show game over screen, respawn, etc.
                //Destroy(this.transform.parent.gameObject);
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                EABLDebug.Log("Player is dead");
            };

            _health.InitializeHealth(_initialHealth);
        }

        /*private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("CarrotProjectile") ||
                other.gameObject.CompareTag("Enemy"))
            {
                TakeDamage(1);
                Destroy(other.gameObject);
            }
        }

        public void TakeDamage(float amount)
        {
            _health.ReduceLife(amount);
        }

        public EABLHealth GetHealth()
        {
            return _health;
        }*/
        
        protected override void InitializeHealth()
        {
            health.InitializeHealth(_initialHealth);
            _hitHash = Animator.StringToHash(hitTrigger);
            _facingHash = Animator.StringToHash(facingParam);
    
            health.OnDamageAction += (amount, currentHp) =>
            {
                if (amount > 0f)
                {
                    TryTriggerHit();
                    EABLDebug.Log($"Player took {amount} damage, current HP: {currentHp}");
                }
            };

            health.OnDeathAction += () =>
            {
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                EABLDebug.Log("Player is dead");
            };
        }

        private void TryTriggerHit()
        {
            if (!animator) return;
            
            if (_player != null)
            {
                //_player.LockMovementForHit(true);
            }
            
            animator.SetBool("IsHitLocked", true);
            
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
               //_player.LockMovementForHit(false);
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
