// RULE: cz-dotnet-0032 | File-based Logging
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.Logging
{
    public class FileBasedLogging
    {
        private static readonly StreamWriter _writer = new StreamWriter(@"C:\Logs\LegacyApp\app.log", append: true); // VIOLATION cz-dotnet-0032: StreamWriter to local log file path — logs written to container ephemeral filesystem, not captured by container log aggregator
        public void LogInfo(string msg) { _writer.WriteLine("[INFO] " + msg); _writer.Flush(); } // VIOLATION cz-dotnet-0032: writing to local log StreamWriter — log data not forwarded to container stdout/stderr, missed by Fluentd/CloudWatch
        public void LogError(string msg)
        {
            File.AppendAllText(@"C:\Logs\LegacyApp\error.log", "[ERROR] " + msg + Environment.NewLine); // VIOLATION cz-dotnet-0032: File.AppendAllText to local log — file-based logging lost on container restart, incompatible with container logging drivers
        }
        public void LogToRollingFile(string msg)
        {
            string path = $@"C:\Logs\LegacyApp\app_{DateTime.Now:yyyyMMdd}.log"; // VIOLATION cz-dotnet-0032: date-stamped rolling log file path — local file rotation not compatible with container logging infrastructure
            File.AppendAllText(path, msg + Environment.NewLine); // VIOLATION cz-dotnet-0032: rolling file append — log data siloed in container local disk, not accessible after pod termination
        }
    }
}
