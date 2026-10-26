using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.UI.Localization
{
    /// <summary>
    /// Clear API for migrating existing Logger calls.
    /// Use Raw* methods to forward unchanged strings.
    /// Use Localized* methods to use resource keys.
    /// </summary>
    public static class LoggerAdapter
    {
        // ----- Async -----
        public static Task<bool> WriteLogasTaskRaw(Logger.LogType type, string moduleName, string stationName, string errMsg, string errorMessage = "", DateTime errorTime = default(DateTime), string functionName = "", int lineNo = 0)
        {
            return Logger.WriteLogasTask(type, moduleName, stationName, errMsg, errorMessage, errorTime, functionName, lineNo);
        }

        public static Task<bool> WriteLogasTaskLocalized(Logger.LogType type, string moduleName, string stationName, string resourceKey, bool includeEnglish = false, DateTime errorTime = default(DateTime), string functionName = "", int lineNo = 0)
        {
            return LocalizedLogger.WriteAsync(type, moduleName, stationName, resourceKey, resourceKey: true, includeEnglish: includeEnglish, errorTime: errorTime, functionName: functionName, lineNo: lineNo);
        }

        // ----- Sync -----
        public static void WriteRaw(Logger.LogType type, string moduleName = "", string stationName = "", string message = "", string errorMessage = "", DateTime? errorTime = null, string functionName = "", int lineNo = 0)
        {
           // Logger.WriteLog(type, moduleName, stationName, message, errorMessage, errorTime, functionName, "", lineNo);
        }

        public static void WriteLocalized(Logger.LogType type, string moduleName, string stationName, string resourceKey, bool includeEnglish = false, string errorMessage = "", DateTime? errorTime = null, string functionName = "", int lineNo = 0)
        {
            LocalizedLogger.Write(type, moduleName, stationName, resourceKey, resourceKey: true, includeEnglish: includeEnglish, errorMessage: errorMessage, errorTime: errorTime, functionName: functionName, lineNo: lineNo);
        }
    }
}
