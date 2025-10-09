using _EABL.Scripts.Core.BaseMono;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    // Base class for all objects that have health.
    // Connects health data with MonoBehaviour logic.
    public abstract class EABLHealthHandlerBase : EABLBaseMono
    {
        protected EABLHealth Health;

        protected virtual void Awake()
        {
            Health = new EABLHealth();
            InitializeHealth();
        }

        protected virtual void OnEnable()
        {
            InitializeHealth();
        }

        protected abstract void InitializeHealth();

        public virtual void TakeDamage(float amount)
        {
            Health.ReduceLife(amount);
        }

        public EABLHealth GetHealth() => Health;
    }
}