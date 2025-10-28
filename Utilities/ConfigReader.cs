using Newtonsoft.Json.Linq;
using System.IO;

namespace SeleniumPOMFramework.Utilities
{
    public static class ConfigReader
    {
        private static readonly JObject _config;

        static ConfigReader()
        {
            var path = "appsettings.json";
            _config = JObject.Parse(File.ReadAllText(path));
        }

        public static string GetSetting(string key)
        {
            return _config[key]?.ToString();
        }
    }
}
