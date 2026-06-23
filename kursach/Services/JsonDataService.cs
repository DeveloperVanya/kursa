using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using kursach.Models;

namespace kursach.Services
{
    public class JsonDataService
    {
        private readonly string _dataDir;
        private static readonly JsonSerializerOptions _opts = new JsonSerializerOptions { WriteIndented = true };

        public JsonDataService(string dataDir = "Data")
        {
            _dataDir = dataDir;
            Directory.CreateDirectory(_dataDir);
        }

        private string GetPath(string file) => System.IO.Path.Combine(_dataDir, file);

        private List<T> Load<T>(string file)
        {
            var path = GetPath(file);
            if (!File.Exists(path)) return new List<T>();
            try
            {
                return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), _opts) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        private void Save<T>(string file, List<T> data)
        {
            try
            {
                File.WriteAllText(GetPath(file), JsonSerializer.Serialize(data, _opts));
            }
            catch
            {
            }
        }

        public List<UserAccount> LoadUsers() => Load<UserAccount>("users.json");
        public void SaveUsers(List<UserAccount> u) => Save("users.json", u);
        public List<TestTask> LoadTasks() => Load<TestTask>("tasks.json");
        public void SaveTasks(List<TestTask> t) => Save("tasks.json", t);
        public List<Topic> LoadTopics() => Load<Topic>("topics.json");
        public void SaveTopics(List<Topic> t) => Save("topics.json", t);
        public List<FormattingTemplate> LoadTemplates() => Load<FormattingTemplate>("templates.json");
        public void SaveTemplates(List<FormattingTemplate> t) => Save("templates.json", t);
        public List<FormattingSession> LoadSessions() => Load<FormattingSession>("sessions.json");
        public void SaveSessions(List<FormattingSession> s) => Save("sessions.json", s);
        public List<ActionLog> LoadLogs() => Load<ActionLog>("actionlog.json");
        public void SaveLogs(List<ActionLog> l) => Save("actionlog.json", l);
    }
}