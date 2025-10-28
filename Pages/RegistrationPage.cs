using System;
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumPOMFramework.Base;
using SeleniumPOMFramework.Drivers;
using SeleniumPOMFramework.Utilities;

namespace RealGuruAutomation.Pages
{
    public class RegistrationPage:BasePage
    {
        public RegistrationPage() : base(DriverManager.Driver) { }

        // User Registration page objects
        private readonly By lblRegister = By.XPath("//h4[normalize-space()='Register Account']");
        private readonly By txtFirstName = By.Id("txtFirstName");
        private readonly By txtLastName = By.Id("txtLastName");
        private readonly By txtEmailAddress = By.Id("txtEmailRegister");
        private readonly By btnSignup = By.XPath("//span[normalize-space()='Sign Up']");
        private readonly By txtRegistrationSuccessMsg = By.Id("swal2-title");

        // User Registration methods/functions
        private void EnterFirstName(string firstName)
        {
            EnterText(txtFirstName, firstName);
        }
        private void EnterLastName(string lastName)
        {
            EnterText(txtLastName, lastName);
        }
        private void EnterEmailAddress(string emailAddress)
        {
            EnterText(txtEmailAddress, emailAddress);
        }

        private void ClickSignupBtn()
        {
            Click(btnSignup);
        }

        private void ValidateUserRegisteredSuccessfully()
        {
            string actualRegistrationMsg = GetText(txtRegistrationSuccessMsg);
            Assert.That(actualRegistrationMsg, Does.Contain("Registration Successful!"));
        }

        public string emailName;
        public string emailAddress;
        string UserPassword;
        public string Email()
        {
            Random random = new Random();
            int randomNumber = random.Next(100, 1000);
            emailName = $"test{randomNumber}";
            emailAddress = $"{emailName}@yopmail.com";
            return emailAddress;
        }

        public void CheckUserRegistration(string firstname, string lastname)
        {
            LogHelper.Info("Clicked Unlock List Button");
            this.EnterFirstName(firstname);
            LogHelper.Info("Entered Firstname");
            this.EnterLastName(lastname);
            LogHelper.Info("Entered Lastname");
            this.EnterEmailAddress(Email());
            LogHelper.Info("Entered email address");
            this.ClickSignupBtn();
            LogHelper.Info("Click Singup button");
            this.ValidateUserRegisteredSuccessfully();
            LogHelper.Info("User is registered successfully");            
        }

        public void CheckUserLoginAfterRegistration()
        {
            var login = new LoginPage();
            login.CheckUserLoginSuccessfullyAfterRegistration(emailAddress, UserPassword);
        }
    }
}
