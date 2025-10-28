using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using SeleniumPOMFramework.Utilities;

namespace SeleniumPOMFramework.Base
{
    public class BasePage
    {
        protected IWebDriver Driver;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
        }

        protected IWebElement WaitForElement(By locator, int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        protected void Click(By locator)
        {
            WaitForElement(locator).Click();
        }

        protected void EnterText(By locator, string text)
        {
            var element = WaitForElement(locator);
            element.Clear();
            element.SendKeys(text);
        }

        public void OpenURL()
        {
            Driver.Navigate().GoToUrl(ConfigReader.GetSetting("BaseUrl"));
            LogHelper.Info("Navigated to Login Page");
        }

        protected bool IsDisplayed(By locator)
        {
            try
            {
                return WaitForElement(locator, 5).Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected string GetText(By locator)
        {
            try
            {
                return WaitForElement(locator, 10).Text.Trim();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
