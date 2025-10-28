using System;
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumPOMFramework.Base;
using SeleniumPOMFramework.Drivers;
using SeleniumPOMFramework.Utilities;

namespace RealGuruAutomation.Pages
{
    public class LoginPage:BasePage
    {
        public LoginPage() : base(DriverManager.Driver) { }

        // Login page objects

        private static readonly By btnUser = By.XPath("//div[@class='user']");
        private static readonly By btnLoginRegister = By.XPath("//a[normalize-space()='Login & Register']");
        private static readonly By txtEmail = By.Id("txtEmail");
        private static readonly By txtPassword = By.Id("txtPassword");
        private static readonly By btnLogin = By.XPath("//span[normalize-space()='Login']");
        private static readonly By Username = By.XPath("//div[@class='name']");


        // Login page methods/functions
        private void ClickUserBtn()
        {
            Click(btnUser);
        }
        private void ClickSignBtn()
        {
            Click(btnLoginRegister);
        }

        private void EnterUsername(string email)
        {
            EnterText(txtEmail, email);
        }

        private void EnterPassword(string password)
        {
            EnterText(txtPassword, password);
        }

        private void ClickLoginBtn()
        {
            Click(btnLogin);
        }

        public void IsUserLoggedIn()
        {
            Assert.That(IsDisplayed(Username), Is.True);
            LogHelper.Info("User is logged in successfully");
        }

        public void RefreshPage()
        {
            try
            {
                Driver.Navigate().Refresh();
                LogHelper.Info("Page refreshed successfully.");
            }
            catch (Exception)
            {
                LogHelper.Error("Failed to refresh the page.");
                throw;
            }
        }
        public void CheckUserLoginSuccessfullyAfterRegistration(string email, string pass)
        {
            this.OpenURL();
            LogHelper.Info("Open URL");
            this.ClickUserBtn();
            LogHelper.Info("Clicked user button");
            this.ClickSignBtn();
            LogHelper.Info("Clicked Login and Register button");
            this.EnterUsername(email);
            LogHelper.Info("Entered email address");
            this.EnterPassword(pass);
            LogHelper.Info("Entered password");
            this.ClickLoginBtn();
            LogHelper.Info("Clicked Login button");
            this.IsUserLoggedIn();
            LogHelper.Info("User is logged in successfully");
        }

        public void CheckUserLogin(string email, string pass)
        {
            LogHelper.Info("Open URL");
            this.ClickUserBtn();
            LogHelper.Info("Clicked user button");
            this.ClickSignBtn();
            LogHelper.Info("Clicked Login and Register button");
            this.EnterUsername(email);
            LogHelper.Info("Entered email address");
            this.EnterPassword(pass);
            LogHelper.Info("Entered password");
            this.ClickLoginBtn();
            LogHelper.Info("Clicked Login button");
        }

    }
}
