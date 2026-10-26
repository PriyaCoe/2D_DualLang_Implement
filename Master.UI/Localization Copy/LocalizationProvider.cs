using System.Globalization;
using System.Resources;

namespace Master.UI.Localization
{
    
    public static class LocalizationProvider
    {
        private static ResourceManager rm =
    new ResourceManager(
        "Master.UI.Localization.Strings",
        typeof(Login).Assembly);

        public static string GetString(string key)
        {
            //var value = rm.GetString(key, new CultureInfo("zh-CN"));
            //return string.IsNullOrEmpty(value) ? key : value;
            var culture = CultureInfo.CurrentUICulture;
            var value = rm.GetString(key, culture);

           
            return string.IsNullOrEmpty(value) ? key : value;
        }
        public static string TestGet(string key)
        {
            return rm.GetString(key, new System.Globalization.CultureInfo("zh-CN"));
        }
    }





}
