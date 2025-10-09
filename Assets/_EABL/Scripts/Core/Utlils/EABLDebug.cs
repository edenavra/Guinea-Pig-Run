using System;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace EABL.Core
{
    // Custom lightweight debug class for conditional logging.
    // Logs are only shown if LOGS_ENABLE is defined.
    public class EABLDebug
    {
        [Conditional("LOGS_ENABLE")]
        public static void Log(object message)
        {
            Debug.Log("EABL Log: " + message);
        }

        [Conditional("LOGS_ENABLE")]
        public static void LogException(object message)
        {
            Debug.LogException(new Exception("EABL LogException: " + message));
        }

        [Conditional("LOGS_ENABLE")]
        public static void LogError(object message)
        {
            Debug.LogError("EABL LogError: " + message);
        }

        [Conditional("LOGS_ENABLE")]
        public static void LogWarning(object message)
        {
            Debug.LogWarning("EABL LogWarning: " + message);
        }
    }
}