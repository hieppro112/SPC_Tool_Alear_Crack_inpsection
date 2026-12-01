using System.IO;

namespace ToolAleart_Inspection
{
    /// <summary>
    /// Ghi log ra file cạnh exe: logs\yyyy-MM-dd.log. Giữ log 30 ngày.
    /// Lỗi khi ghi log (ổ đầy, không có quyền...) được bỏ qua để không làm dừng tool.
    /// </summary>
    internal static class AppLog
    {
        private const int KeepDays = 30;

        private static readonly object _lock = new();
        private static readonly string _dir = Path.Combine(AppContext.BaseDirectory, "logs");
        private static DateTime _lastCleanup = DateTime.MinValue;

        public static void Info(string message) => Write("INFO ", message);

        public static void Error(string message, Exception? ex = null) =>
            Write("ERROR", ex == null ? message : $"{message} | {ex.GetType().Name}: {ex.Message}");

        private static void Write(string level, string message)
        {
            try
            {
                lock (_lock)
                {
                    Directory.CreateDirectory(_dir);
                    DateTime now = DateTime.Now;
                    string file = Path.Combine(_dir, now.ToString("yyyy-MM-dd") + ".log");
                    File.AppendAllText(file, $"{now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}");

                    if (now.Date != _lastCleanup.Date)
                    {
                        _lastCleanup = now;
                        foreach (string old in Directory.GetFiles(_dir, "*.log"))
                        {
                            if (File.GetLastWriteTime(old) < now.AddDays(-KeepDays))
                                File.Delete(old);
                        }
                    }
                }
            }
            catch
            {
                // không để lỗi ghi log làm hỏng vòng kiểm tra
            }
        }
    }
}
