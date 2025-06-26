using _EABL.Scripts.Core.BaseMono;

namespace EABL.Core
{
    public class EABLMonoManagerObject : EABLBaseMono
    {
        public static EABLMonoManagerObject Instance { get; private set; }
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
        }
    }
}