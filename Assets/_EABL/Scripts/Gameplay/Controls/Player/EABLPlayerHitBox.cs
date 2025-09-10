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
        [Header("Settings")]
        private int _initialHealth = 10;
        
        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string facingParam = "Facing";
        //private EABLPlayerAnimDriver _anim;
        
        [Header("Filter (optional)")]
        [SerializeField] private LayerMask allowedSourceLayers;
        [SerializeField] private string[] allowedSourceTags;
        
        private int _hitHash;
        private int _facingHash;
        private EABLPlayer _player;

        protected override void Awake()
        {
            base.Awake();

            // חיפוש Animator – קודם כל בהורה, ואם לא מצאנו אז גם באובייקט עצמו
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
            // אתחול Hashים לפי השמות שניתנים ב־SerializeField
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
                _player.LockMovementForHit(true);
            }

            int hitLayerIndex = animator.GetLayerIndex("HitLayer");

            if (hitLayerIndex != -1)
            {
                animator.SetLayerWeight(hitLayerIndex, 1f);
            }

            // חיזוק העדכון של הפנים כדי למנוע תקיעה
            if (_facingHash != -1 && HasParameter(animator, _facingHash))
            {
                int currentFacing = animator.GetInteger(_facingHash);
                animator.SetInteger(_facingHash, currentFacing);
                EABLDebug.Log($"Triggering Hit animation! Facing: {currentFacing}");
            }

            animator.SetTrigger(_hitHash);
    
            // *הוסרה הקריאה ל־Coroutine כי עכשיו נשתמש ב־Animation Event*
            // StartCoroutine(DisableHitLayerAfterAnimation(...));
            StartCoroutine(DisableHitLayerAfterAnimation(animator.GetCurrentAnimatorClipInfo(1)[0].clip.length));
        }

// ← זו הפונקציה שתיקרא מסוף האנימציה (Event)           
        public void OnHitAnimationEnd()
        {
            if (!animator) return;

            int hitLayerIndex = animator.GetLayerIndex("HitLayer");
            if (hitLayerIndex != -1)
            {
                animator.SetLayerWeight(hitLayerIndex, 0f);
                EABLDebug.Log("Hit animation ended, HitLayer disabled.");
            }
            if (_player != null)
            {
               _player.ForceShowCurrentModel();
            }
            if (_player != null)
            {
                _player.LockMovementForHit(false);
            }
        }



        private IEnumerator DisableHitLayerAfterAnimation(float delay)
        {
            yield return new WaitForSeconds(delay);
            int hitLayerIndex = animator.GetLayerIndex("HitLayer");
            if (hitLayerIndex != -1)
            {
                animator.SetLayerWeight(hitLayerIndex, 0f);
            }
        }



        // אופציונלי: אם יש נקודת קוד שמוסרת גם מקור, אפשר לקרוא לפונקציה הזו במקום/בנוסף:
        public void OnDamagedBy(GameObject source, float amount)
        {
            if (amount <= 0f) return;
            if (!IsSourceAllowed(source)) return;
            TryTriggerHit();
        }

        private bool IsSourceAllowed(GameObject source)
        {
            if (!source) return true;

            // Layer filtering
            if (allowedSourceLayers.value != 0)
            {
                if ((allowedSourceLayers.value & (1 << source.layer)) == 0)
                    return false;
            }

            // Tag filtering
            if (allowedSourceTags != null && allowedSourceTags.Length > 0)
            {
                foreach (var tag in allowedSourceTags)
                {
                    if (!string.IsNullOrEmpty(tag) && source.CompareTag(tag))
                        return true;
                }
                return false;
            }

            return true;
        }

        // פונקציה לבדיקה אם פרמטר קיים באנימטור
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
