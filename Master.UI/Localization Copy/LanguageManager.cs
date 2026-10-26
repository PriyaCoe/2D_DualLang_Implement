//using System.Globalization;
//using System.Threading;

//namespace Master.UI.Localization
//{
//    public static class LanguageManager
//    {
//        public static void SetLanguage(string language)
//        {
//            CultureInfo culture = language == "Chinese"
//                ? new CultureInfo("zh-CN")
//                : new CultureInfo("en-US");

//            CultureInfo.DefaultThreadCurrentCulture = culture;
//            CultureInfo.DefaultThreadCurrentUICulture = culture;
//            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
//            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
//            Properties.Resources.Culture = culture;
//        }
//    }
//}

//using System.Globalization;
//using System.Threading;
//using System.IO;
//using System.Windows.Forms;

//namespace Master.UI.Localization
//{
//    public static class LanguageManager
//    {
//        public static string CurrentLanguage { get; private set; }

//        public static void SetLanguage(string language)
//        {
//            CurrentLanguage = language;

//            CultureInfo culture = language == "Chinese"
//                ? new CultureInfo("zh-CN")
//                : new CultureInfo("en-US");

//            Thread.CurrentThread.CurrentCulture = culture;
//            Thread.CurrentThread.CurrentUICulture = culture;

//            // Load RESX dynamically
//            string baseDir = Path.Combine(
//                Application.StartupPath,
//                "..", "..", "Localization"
//            );

//            string filePath = language == "Chinese"
//                ? Path.Combine(baseDir, "Strings.zh-CN.resx")
//                : Path.Combine(baseDir, "Strings.resx");

//            RuntimeResourceProvider.Load(Path.GetFullPath(filePath));
//        }
//    }
//}


using System.Globalization;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace Master.UI.Localization
{
    public static class LanguageManager
    {
        public static string CurrentLanguage { get; private set; }

        // Cache available languages
        private static Dictionary<string, string> languageFiles =
            new Dictionary<string, string>();

        // Load available languages (reuse everywhere)
        public static Dictionary<string, string> GetAvailableLanguages()
        {
            if (languageFiles.Count > 0)
                return languageFiles;

            string baseDir = Path.Combine(
                Application.StartupPath,
                "..", "..", "Localization"
            );

            var files = Directory.GetFiles(baseDir, "Strings*.resx");

            languageFiles.Clear();

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);

                if (fileName == "Strings")
                {
                    languageFiles["English"] = file;
                }
                else
                {
                    string langCode = fileName.Replace("Strings.", "").Trim();
                    languageFiles[langCode] = file;
                }
            }

            return languageFiles;
        }

        public static void SetLanguage(string language)
        {
            CurrentLanguage = language;

            var languages = GetAvailableLanguages();

            // Map language to Culture
            CultureInfo culture;

            if (language == "English")
                culture = new CultureInfo("en-US");
            else if (language == "zh-CN" || language == "Chinese")
                culture = new CultureInfo("zh-CN");
            else
                culture = new CultureInfo(language); // supports fr, de, etc.

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Get correct RESX dynamically
            string filePath;

            if (language == "English")
            {
                filePath = languages["English"];
            }
            else
            {
                filePath = languages.ContainsKey(language)
                    ? languages[language]
                    : languages["English"]; // fallback
            }

            RuntimeResourceProvider.Load(Path.GetFullPath(filePath));
        }
    }
}