using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RealGuruAutomation.Pages;
using SeleniumPOMFramework.Base;
using SeleniumPOMFramework.Pages;
using SeleniumPOMFramework.Utilities;

namespace RealGuruAutomation.Tests
{
    [TestFixture]
    public class TestSuites : BaseTest
    {
        private SearchAddressPage searchAddress;
        private JObject data;
        private LoginPage userLogin;
        private RegistrationPage userRegister;
        private EmailConfig getPasswordFromEmail;

        [SetUp]
        public void Setup()
        {
            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
            LogHelper.Info("Test Started: " + TestContext.CurrentContext.Test.Name);
            searchAddress = new SearchAddressPage();
            userRegister = new RegistrationPage();
            userLogin = new LoginPage();
            getPasswordFromEmail = new EmailConfig();
            data = JsonReader.GetTestData("testData");
            searchAddress.OpenURL();            
        }

        [Test]
        [Retry(2)]
        public void VerifyUnlockListingsCanBeOpened()
        {           
            searchAddress.SearchAddress(data["address"].ToString());
            searchAddress.ClickOpenList();
            searchAddress.CheckIfPropertyDetailPageOpen();            
        }

    
        [Test]
        [Retry(2)]
        public void VerifyLockedListingNeedsRegistration()
        {
            searchAddress.SearchAddress(data["address"].ToString());
            searchAddress.ClickUnlockListBtn();
            userRegister.CheckUserRegistration("Babulal", "QA");
            getPasswordFromEmail.GetEmailAndPasswordFromEmailAfterUserRegistration(userRegister.emailName);
            userLogin.CheckUserLoginSuccessfullyAfterRegistration(userRegister.emailAddress, getPasswordFromEmail.UserPassword);
        }

      
        [Test]
        [Retry(2)]
        public void VerifyUserLoginFunctionality()
        {
            userLogin.CheckUserLogin(data["username"].ToString(), data["password"].ToString());
            userLogin.IsUserLoggedIn();
        }

        [Test]
        [Retry(2)]
        public void VerifyUserCanSeeAllListingsAfterLogin()
        {
            this.VerifyUserLoginFunctionality();
            searchAddress.SearchAddress(data["address"].ToString());
            searchAddress.CheckUserCanSeeAllListingsAfterUserLogin();
        }     

    }
}
