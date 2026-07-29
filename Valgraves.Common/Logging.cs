using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Valgraves.Common
{
    public enum LoggingLevel
    {
        Info,
        Warning,
        Error
    }
    
    /// <summary>
    /// Helpers for logging.
    /// </summary>
    public static class Logging
    {
        public static LoggingLevel LoggingLevel { get; set; } = LoggingLevel.Error;

        private static void LogInternal(Action<string> logAction, string file, int line, string message)
        {
            string fileName = Path.GetFileNameWithoutExtension(file); 
            string logText = $"[{fileName}:{line}] {message}";
            logAction?.Invoke(logText);
        }
        
        /// <summary>
        /// Logs out an informational message. Disabled by default.
        /// </summary>
        public static void WriteLine(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            if (LoggingLevel.Info == LoggingLevel)
            {
                LogInternal(Log.WriteLine, file, line, message);
            }
        }
        
        /// <summary>
        /// Logs out a warning message. Disabled by default.
        /// </summary>
        public static void Warning(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            if (LoggingLevel.Warning >= LoggingLevel)
            {
                LogInternal(Log.Warning, file, line, message);
            }
        }
        
        /// <summary>
        /// Logs out an error message.
        /// </summary>
        public static void Error(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            LogInternal(Log.Error, file, line, message);
        }
    }
}