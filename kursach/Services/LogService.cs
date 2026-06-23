using System;
using System.IO;
using kursach.Models;

namespace kursach.Services
{
    public class LogService
    {
        private readonly JsonDataService _data;
        private readonly string _logFile = System.IO.Path.Combine("Data", "log.txt");

        public LogService(JsonDataService data)
        {
            _data = data;
        }

        public void Log(string userId, string action, string details = "")
        {
            var entry = new ActionLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                Timestamp = DateTime.Now
            };

            try
            {
                Directory.CreateDirectory("Data");
                string txtLine = $"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss}] [{action}] User={userId} {details}{Environment.NewLine}";
                File.AppendAllText(_logFile, txtLine);
            }
            catch
            {
            }

            try
            {
                var logs = _data.LoadLogs();
                logs.Add(entry);
                _data.SaveLogs(logs);
            }
            catch
            {
            }
        }
    }
}