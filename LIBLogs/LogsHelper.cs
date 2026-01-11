using Serilog;
using System;
using System.Runtime.CompilerServices;

namespace LIBLogs
{
    public class LogsHelper
    {
        private static string name = "log.txt";

        public static void Log(Exception ex, [CallerLineNumber] int line = -1,
            [CallerFilePath] string path = null, [CallerMemberName] string name = null)
        {
            var log = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(LogsHelper.name)
                .CreateLogger();

            log.Information(
                "Date: " + DateTime.Now + Environment.NewLine +
                "Line: " + line + Environment.NewLine +
                "Path: " + path + Environment.NewLine +
                "Name: " + name + Environment.NewLine +
                "Data: " + ex.ToString());
        }
    }
}