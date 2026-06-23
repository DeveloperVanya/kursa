using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using kursach.Models;

namespace kursach.Services
{
    public class ExportService
    {
        public void ExportToTxt(List<TestTask> tasks, string filePath)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < tasks.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {tasks[i].QuestionText}");
                foreach (var a in tasks[i].Answers.OrderBy(x => x.OrderIndex))
                    sb.AppendLine($"    {a.Label} {a.OptionText}");
                sb.AppendLine();
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void ExportToJson(List<TestTask> tasks, string filePath)
            => File.WriteAllText(filePath,
                JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }),
                Encoding.UTF8);

        public void ExportToGoogleForms(List<TestTask> tasks, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Question,Option A,Option B,Option C,Option D,Correct Answer,Points");
            foreach (var t in tasks)
            {
                var ans = t.Answers.OrderBy(x => x.OrderIndex).ToArray();
                string Get(int i) => i < ans.Length ? ans[i].OptionText.Replace(",", ";").Replace("\"", "'") : "";
                var correct = t.Answers.FirstOrDefault(a => a.IsCorrect)?.Label ?? "";
                sb.AppendLine(string.Join(",",
                    $"\"{t.QuestionText.Replace("\"", "'")}\"",
                    $"\"{Get(0)}\"", $"\"{Get(1)}\"", $"\"{Get(2)}\"", $"\"{Get(3)}\"",
                    $"\"{correct}\"", "1"));
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public string GenerateFormattingReport(List<FormattingResult> results)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Звіт форматування ===");
            sb.AppendLine($"Дата: {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Оброблено: {results.Count}  |  Виправлень: {results.Sum(r => r.Corrections)}  |  З помилками: {results.Count(r => r.Errors.Count > 0)}");
            sb.AppendLine();
            foreach (var r in results.Where(x => x.Errors.Count > 0))
            {
                sb.AppendLine($"[{r.TaskId}] Якість: {r.QualityIndex:F0}%");
                foreach (var e in r.Errors) sb.AppendLine($"  - {e}");
            }
            return sb.ToString();
        }
    }
}