using System.Threading;
using OpenQA.Selenium;
using SeleniumPOMFramework.Base;
using SeleniumPOMFramework.Drivers;
using SeleniumPOMFramework.Utilities;

namespace RealGuruAutomation.Pages
{
    public class EmailConfig:BasePage
    {
        public EmailConfig() : base(DriverManager.Driver) { }

        // Email config objects
        private static readonly By EmailField = By.Id("login");
        private static readonly By CheckEmailBtn = By.Id("refreshbut");
        private static readonly By emailFrame = By.Id("ifmail");
        private static readonly By lblPassword = By.XPath("//tbody[1]/tr[1]/td[2]/p[1]");

        // Email config methods/functions
        private void EnterEmail(string email)
        {
            EnterText(EmailField, email);
        }

        private void ClickCheckBtn()
        {
            Click(CheckEmailBtn);
        }

        public string UserPassword;
        public string GetEmailAndPasswordFromEmailAfterUserRegistration(string email)
        {
            Driver.Navigate().GoToUrl("https://yopmail.com/");
            EnterEmail(email);
            ClickCheckBtn();
            Thread.Sleep(5000);
            IWebElement emailFrame = Driver.FindElement(By.Id("ifmail"));
            Driver.SwitchTo().Frame(emailFrame);
            WaitForElement(lblPassword);
            UserPassword = GetText(lblPassword);
            LogHelper.Info("Extracted username and password from email");
            return UserPassword;            
        }


    }
}
