using System.Collections;
using System.Collections.Generic;
using System.Resources;

namespace Master.UI.Localization
{
    public static class RuntimeResourceProvider
    {
        private static Dictionary<string, string> _resources
            = new Dictionary<string, string>();

        public static void Load(string filePath)
        {
            _resources.Clear();

            using (ResXResourceReader reader = new ResXResourceReader(filePath))
            {
                foreach (DictionaryEntry entry in reader)
                {
                    if (entry.Key != null)
                    {
                        _resources[entry.Key.ToString()] =
                            entry.Value?.ToString() ?? "";
                    }
                }
            }
        }

        public static string GetString(string key)
        {
            return _resources.ContainsKey(key)
                ? _resources[key]
                : $"[{key}]"; // fallback
        }
    }
}