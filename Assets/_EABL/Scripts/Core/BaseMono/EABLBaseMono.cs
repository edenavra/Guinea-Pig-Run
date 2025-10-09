using _EABL.Scripts.Core.Managers;
using UnityEngine;

namespace _EABL.Scripts.Core.BaseMono
{
    // Base class for all custom MonoBehaviours in the project.
    // Provides quick access to the global Core Manager instance.
    public class EABLBaseMono : MonoBehaviour
    {
        protected EABLCoreManager Manager => EABLCoreManager.Instance;
    }
}