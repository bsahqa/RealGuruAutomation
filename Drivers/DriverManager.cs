using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace SeleniumPOMFramework.Drivers
{
    public static class DriverManager
    {
        [ThreadStatic]
        private static IWebDriver _driver;

        public static IWebDriver Driver
        {
            get
            {
                if (_driver == null)
                    InitializeDriver();
                return _driver;
            }
        }

        private static void InitializeDriver()
        {
            ChromeOptions options = new ChromeOptions();
            var headless = Utilities.ConfigReader.GetSetting("Headless");
            if (!string.IsNullOrEmpty(headless) && headless.ToLower() == "true")
            options.AddArgument("--headless=new");
            options.AddArgument("--start-maximized");
            options.AddArgument("--incognito");
            options.AddArgument("force-device-scale-factor=0.70");
            
            _driver = new ChromeDriver(options);
        }

        public static void QuitDriver()
        {
            _driver?.Quit();
            _driver = null;
        }
    }
}
