namespace Shakti.Core
{
    using UnityEngine;

    public enum LogType
    {
        Message,
        Warning,
        Error
    }

    public static class Logger
    {
        [System.Diagnostics.Conditional("ENABLE_LOGS")]
        public static void Log(string message, LogType logType = LogType.Message)
        {
            switch (logType)
            {
                case LogType.Message:
                    Debug.Log(message);
                    break;
                case LogType.Warning:
                    Debug.LogWarning(message);
                    break;
                case LogType.Error:
                    Debug.LogError(message);
                    break;
            }
        }
    }

}