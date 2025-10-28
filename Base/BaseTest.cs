using NUnit.Framework;
using SeleniumPOMFramework.Drivers;
using SeleniumPOMFramework.Utilities;
using AventStack.ExtentReports;

namespace SeleniumPOMFramework.Base
{
    public class BaseTest
    {
        protected ExtentReports extent;
        protected ExtentTest test;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            extent = ReportManager.CreateInstance();
            LogHelper.Setup();
        }       

        [TearDown]
        public void TearDown()
        {
            var result = TestContext.CurrentContext.Result.Outcome.Status;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            if (result == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                test.Pass("Test Passed");
                LogHelper.Info("Test Passed Successfully");
            }
            else
            {
                test.Fail("Test Failed: " + errorMessage);
                LogHelper.Error("Test Failed: " + errorMessage);
            }

            DriverManager.QuitDriver();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            extent.Flush();
        }
    }
}
