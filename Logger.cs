using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Settings.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SeriLogDemo
{
    public class Logger
    {
        /// <summary>
        /// Serilog接口
        /// </summary>
        private readonly Serilog.Core.Logger _logger;

        /// <summary>
        /// 日志记录锁
        /// </summary>
        private static object _logDictionaryLocker = new();

        /// <summary>
        /// 日志字典
        /// </summary>
        private static Dictionary<string, Logger> _logDictionary = new();

        private Logger(string logFileName)
        {
            _logger = LogHelper.GetLogger(LogHelper.ConfigurationRoot, logFileName);
        }

        public static Logger Instance(string logName = "default")
        {
            if (!_logDictionary.ContainsKey(logName))
            {
                lock (_logDictionaryLocker)
                {
                    if (!_logDictionary.ContainsKey(logName))
                    {
                        _logDictionary.Add(logName, new Logger(logName));
                    }
                }
            }
            return _logDictionary[logName];
        }

        private static class LogHelper
        {
            /// <summary>
            /// 配置文件名称
            /// </summary>
            private const string LogName = "SeriLog.json";

            /// <summary>
            /// 配置文件中节点名称
            /// </summary>
            private const string SectionName = "Serilog";

            private static IConfigurationRoot _configurationRoot;

            public static IConfigurationRoot ConfigurationRoot
            {
                get
                {
                    if (_configurationRoot == null)
                    {
                        EnsureConfiguration();
                    }
                    return _configurationRoot;
                }
            }

            private static void EnsureConfiguration()
            {
                string configPath = GetLogConfigDirectory();
                var configuration = new ConfigurationBuilder()
                   .SetBasePath(configPath)
                   .AddJsonFile(LogName)
                   .Build();
                _configurationRoot = configuration;
            }

            // 日志文件的基路径
            private static string GetLogDirectory()
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }

            // 配置文件的路径
            private static string GetLogConfigDirectory()
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }

            public static Serilog.Core.Logger GetLogger(IConfigurationRoot configuration, string name = "")
            {
                var sectionName = string.IsNullOrEmpty(name) ? SectionName : $"{SectionName}:{name}";
                var option = new ConfigurationReaderOptions()
                {
                    SectionName = sectionName
                };
                return new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration, option)
                    .CreateLogger();
            }
        }

        public void Debug(string message)
        {
            _logger.Debug(message);
        }

        public void Info(string message)
        {
            _logger.Information(message);
        }

        public void Warn(string message)
        {
            _logger.Warning(message);
        }

        public void Error(string message)
        {
            _logger.Error(message);
        }

        public void Error(string message, Exception ex)
        {
            _logger.Error(ex, message);
        }

        public void Fatal(string message)
        {
            _logger.Fatal(message);
        }
    }
}