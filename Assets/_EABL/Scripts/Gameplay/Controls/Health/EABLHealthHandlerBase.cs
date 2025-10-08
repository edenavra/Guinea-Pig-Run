using _EABL.Scripts.Core.BaseMono;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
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

        public EABLHealth GetHealth()
        {
            return Health;
        }
    }
}