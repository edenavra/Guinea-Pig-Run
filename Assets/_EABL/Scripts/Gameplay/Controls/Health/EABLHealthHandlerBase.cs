using _EABL.Scripts.Core.BaseMono;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    public abstract class EABLHealthHandlerBase : EABLBaseMono
    {
        protected EABLHealth health;

        protected virtual void OnEnable()
        {
            InitializeHealth();
        }

        protected virtual void Awake()
        {
            health = new EABLHealth();
            InitializeHealth();
        }

        protected abstract void InitializeHealth();

        public virtual void TakeDamage(float amount)
        {
            health.ReduceLife(amount);
        }

        public EABLHealth GetHealth()
        {
            return health;
        }
    }
}