using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumPOMFramework.Base;
using SeleniumPOMFramework.Drivers;
using SeleniumPOMFramework.Utilities;

namespace SeleniumPOMFramework.Pages
{
    public class SearchAddressPage : BasePage
    {
        public SearchAddressPage() : base(DriverManager.Driver) { }

        // Address search elements
        private readonly By txtSearchBox = By.Id("searchAddressNew");
        private readonly By lstSelectAddress = By.CssSelector("li[class='0 '] p[class='address']");
        private readonly By lblUnlockList = By.XPath("(//a[text()='Unlock Full Listing Details'])[1]");
        private readonly By imgOpenList = By.XPath("(//div[@class=\"box-house hover-img\"]/div[2]/div/div)[1]");
        private readonly By PropertyDetailPage = By.XPath("//h4[normalize-space()='Ask About This Property']");
       
        // Address Search Method/Functions
        public void OpenURL()
        {
            Driver.Navigate().GoToUrl(ConfigReader.GetSetting("BaseUrl"));
            LogHelper.Info("Navigated to Login Page");
        }

        public void SearchAddress(string address)
        {
            EnterText(txtSearchBox, address);
            LogHelper.Info("Entered address");
            Click(lstSelectAddress);
            LogHelper.Info("Clickeed address from dropdown list");
        }

        public bool IsUnlockFullListingDetailsVisible()
        {
            return IsDisplayed(lblUnlockList);
        }

        public void CheckUserCanSeeAllListingsAfterUserLogin()
        {
            Assert.That(IsUnlockFullListingDetailsVisible, Is.False);
            LogHelper.Info("All listings are opened");
        }

        public void ClickUnlockListBtn()
        {
            Click(lblUnlockList);
        }

        public void ClickOpenList()
        {
            Click(imgOpenList);
        }

        public void CheckIfPropertyDetailPageOpen()
        {
            string actualPropertiesTxt = GetText(PropertyDetailPage);
            Assert.That(actualPropertiesTxt, Does.Contain("Ask About This Property"));
            LogHelper.Info("Properties page is open successfully");
        }   

    }
}
