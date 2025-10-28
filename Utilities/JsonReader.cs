using Newtonsoft.Json.Linq;
using System.IO;

namespace SeleniumPOMFramework.Utilities
{
    public static class JsonReader
    {
        public static JObject GetTestData(string fileName)
        {
            string filePath = Path.Combine("TestData", $"{fileName}.json");
            string jsonContent = File.ReadAllText(filePath);
            return JObject.Parse(jsonContent);
        }
    }
}
