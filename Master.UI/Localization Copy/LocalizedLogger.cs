using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using ExceptionLib;

namespace Master.UI.Localization
{
    /// <summary>
    /// Resolve localized text (RuntimeResourceProvider / compiled resources)
    /// and forward to the existing Logger DLL.
    /// </summary>
    public static class LocalizedLogger
    {
        private static readonly ResourceManager CompiledRm =
            new ResourceManager("Master.UI.Localization.Strings", typeof(LanguageManager).Assembly);

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;

            // Try runtime loaded RESX first
            try
            {
                var val = RuntimeResourceProvider.GetString(key);
                if (!string.IsNullOrEmpty(val) && val != $"[{key}]") return val;
            }
            catch { /* ignore */ }

            // fallback to compiled resources in assembly
            try
            {
                var val = CompiledRm.GetString(key, CultureInfo.CurrentUICulture);
                if (!string.IsNullOrEmpty(val)) return val;
            }
            catch { /* ignore */ }

            // fallback to the key itself to make missing keys visible
            return $"[{key}]";
        }

        public static string GetEnglish(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            try
            {
                var val = CompiledRm.GetString(key, new CultureInfo("en-US"));
                if (!string.IsNullOrEmpty(val)) return val;
            }
            catch { /* ignore */ }
            return string.Empty;
        }

        public static void Write(Logger.LogType type, string moduleName, string stationName, string resourceKeyOrText, bool resourceKey = true, bool includeEnglish = false, string errorMessage = "", DateTime? errorTime = null, string functionName = "", int lineNo = 0)
        {
            string message;
            if (resourceKey)
            {
                message = Get(resourceKeyOrText);
                if (includeEnglish)
                {
                    var en = GetEnglish(resourceKeyOrText);
                    if (!string.IsNullOrEmpty(en) && !string.Equals(en, message, StringComparison.OrdinalIgnoreCase))
                        message = $"{message} [EN: {en}]";
                }
                errorMessage = Get(resourceKeyOrText);
                //errorMessage = resourceKeyOrText ?? string.Empty;
            }
            else
            {
                errorMessage = Get(resourceKeyOrText);
            }

            // Forward to the existing Logger.Write
            //Logger.WriteLog(type, moduleName, stationName, errorMessage, errorMessage, errorTime, functionName, "", lineNo);
        }

        public static Task<bool> WriteAsync(Logger.LogType type, string moduleName, string stationName, string resourceKeyOrText, bool resourceKey = true, bool includeEnglish = false, DateTime errorTime = default(DateTime), string functionName = "", int lineNo = 0)
        {
            string message;
            if (resourceKey)
            {
                message = Get(resourceKeyOrText);
                if (includeEnglish)
                {
                    var en = GetEnglish(resourceKeyOrText);
                    if (!string.IsNullOrEmpty(en) && !string.Equals(en, message, StringComparison.OrdinalIgnoreCase))
                        message = $"{message} [EN: {en}]";
                }
            }
            else
            {
                message = resourceKeyOrText ?? string.Empty;
            }

            // Forward to the existing Logger.WriteLogasTask
            return Logger.WriteLogasTask(type, moduleName, stationName, message, string.Empty, errorTime, functionName, lineNo);
        }

        // Optional helper to log both localized and raw text
        public static void WriteLocalizedAndRaw(Logger.LogType type, string moduleName, string stationName, string resourceKey, string rawFallback, bool includeEnglish = true, string errorMessage = "", DateTime? errorTime = null, string functionName = "", int lineNo = 0)
        {
            var localized = Get(resourceKey);
            var en = GetEnglish(resourceKey);
            var message = localized;
            if (includeEnglish && !string.IsNullOrEmpty(en) && !string.Equals(en, localized, StringComparison.OrdinalIgnoreCase))
                message = $"{localized} [EN: {en}]";
            if (string.IsNullOrWhiteSpace(localized) && !string.IsNullOrWhiteSpace(rawFallback))
                message = rawFallback;

            //Logger.WriteLog(type, moduleName, stationName, message, errorMessage, errorTime, functionName, "", lineNo);
        }
    }
}
