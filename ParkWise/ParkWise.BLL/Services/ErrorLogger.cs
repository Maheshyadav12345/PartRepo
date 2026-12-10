using System;
using System.IO;
using System.Text;

namespace ParkWise.BLL
{
    /// <summary>Centralised error logging to a daily text file (never shown to the user).</summary>
    public static class ErrorLogger
    {
        private static readonly object Sync = new object();

        public static void Log(Exception ex, string folder)
        {
            try
            {
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, "error-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                var sb = new StringBuilder();
                sb.AppendLine("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "]");
                sb.AppendLine(ex.ToString());
                sb.AppendLine(new string('-', 60));
                lock (Sync) File.AppendAllText(file, sb.ToString());
            }
            catch
            {
                // Logging must never throw.
            }
        }
    }
}
