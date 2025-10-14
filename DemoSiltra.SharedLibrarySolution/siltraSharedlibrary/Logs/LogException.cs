
using Serilog;

namespace siltraSharedlibrary.Logs
{
    public static  class LogException
    {
        public static void LogExceptions(this Exception ex)
        {
            LogToFile(ex.Message);
            LogToConsole(ex.Message);
            LogToDebugger(ex.Message);

        }

        public static void LogToFile(string message) => Log.Information(message);
        public static void LogToConsole(string message) => Log.Warning(message);

        public static void LogToDebugger(string message) => Log.Debug(message);

    }
}
