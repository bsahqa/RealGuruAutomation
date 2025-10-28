using log4net;
using log4net.Config;
using System;
using System.IO;
using System.Reflection;

namespace SeleniumPOMFramework.Utilities
{
    public static class LogHelper
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void Setup()
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
        }

        public static void Info(string message) => log.Info(message);
        public static void Error(string message) => log.Error(message);
    }
}
