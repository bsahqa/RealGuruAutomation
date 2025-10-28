using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace SeleniumPOMFramework.Utilities
{
    public static class ReportManager
    {
        public static ExtentReports CreateInstance()
        {
            string reportDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            Directory.CreateDirectory(reportDir);

            // Append date & time to report name (e.g., TestReport_2025-10-09_13-45-30.html)
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string reportPath = Path.Combine(reportDir, $"TestReport_{timestamp}.html");

            var htmlReporter = new ExtentSparkReporter(reportPath);
            htmlReporter.Config.DocumentTitle = "Automation Test Report";
            htmlReporter.Config.ReportName = "Regression Suite";
            htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

            var extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
            extent.AddSystemInfo("Environment", "QA");
            extent.AddSystemInfo("Tester", "Babulal Sah");

            return extent;
        }
    }
}
