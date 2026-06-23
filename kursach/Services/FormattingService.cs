using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using kursach.Models;

namespace kursach.Services
{
    public class FormattingService
    {
        private static readonly Regex _answerPrefix =
            new Regex(@"^([A-Ea-e][\.\)]|\d+[\.\)])\s+", RegexOptions.Compiled);
        private static readonly Regex _questionPrefix =
            new Regex(@"^\d+[\.\)]\s+|^Q:\s+", RegexOptions.Compiled);

        public FormattingResult Format(TestTask task, FormattingTemplate template)
        {
            var result = new FormattingResult { TaskId = task.Id };
            int corrections = 0;
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(task.QuestionText))
            {
                errors.Add("Текст питання порожній.");
                task.FormattingStatus = FormattingStatus.NeedsReview;
                result.Errors = errors;
                result.QualityIndex = 0;
                return result;
            }

            if (task.QuestionText.Length > template.MaxQuestionLength)
                errors.Add($"Питання занадто довге ({task.QuestionText.Length} симв., макс {template.MaxQuestionLength}).");

            var cleaned = Regex.Replace(task.QuestionText.Trim(), @"\s{2,}", " ");
            if (cleaned != task.QuestionText) { task.QuestionText = cleaned; corrections++; }

            var labels = new[] { "A", "B", "C", "D", "E" };
            var seenLabels = new HashSet<string>();

            if (task.Answers.Count < template.MinAnswerCount)
                errors.Add($"Замало варіантів (є {task.Answers.Count}, мінімум {template.MinAnswerCount}).");

            for (int i = 0; i < task.Answers.Count; i++)
            {
                var ans = task.Answers[i];
                ans.OrderIndex = i;
                string newLabel = template.AnswerLabelStyle.Contains(")")
                    ? $"{labels[Math.Min(i, 4)]})"
                    : $"{labels[Math.Min(i, 4)]}.";
                if (ans.Label != newLabel) { ans.Label = newLabel; corrections++; }

                var cleanAns = _answerPrefix.Replace(ans.OptionText.Trim(), "").Trim();
                if (cleanAns != ans.OptionText) { ans.OptionText = cleanAns; corrections++; }

                if (string.IsNullOrWhiteSpace(ans.OptionText))
                    errors.Add($"Варіант {ans.Label} порожній.");
                if (!seenLabels.Add(ans.Label))
                    errors.Add($"Дубльована позначка: {ans.Label}.");
            }

            if (task.QuestionType == QuestionType.SingleChoice)
            {
                var correct = task.Answers.Where(a => a.IsCorrect).ToList();
                if (correct.Count > 1)
                    errors.Add("Одиночне питання має більше одного правильного варіанту.");
                else if (correct.Count == 0)
                    errors.Add("Не вибрано правильну відповідь.");
            }

            task.FormattingErrorCount = errors.Count;
            task.QualityIndex = Math.Clamp(100 - (errors.Count * 15) - (corrections > 3 ? 10 : 0), 0, 100);
            task.FormattingStatus = errors.Count == 0
                ? FormattingStatus.Valid
                : (errors.Count <= 2 ? FormattingStatus.HasErrors : FormattingStatus.NeedsReview);
            task.UpdatedAt = DateTime.Now;

            result.Corrections = corrections;
            result.Errors = errors;
            result.QualityIndex = task.QualityIndex;
            result.FormattedPreview = BuildPreview(task, template);
            return result;
        }

        private string BuildPreview(TestTask task, FormattingTemplate template)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{template.QuestionPrefixStyle} {task.QuestionText}");
            foreach (var a in task.Answers.OrderBy(x => x.OrderIndex))
                sb.AppendLine($"{new string(' ', template.IndentSize)}{a.Label} {a.OptionText}");
            return sb.ToString();
        }

        public TestTask? ParseFromText(string rawText, string authorId)
        {
            if (string.IsNullOrWhiteSpace(rawText)) return null;
            var task = new TestTask { AuthorId = authorId, SourceText = rawText };
            var lines = rawText.Replace("\r", "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int orderIdx = 0;
            foreach (var line in lines)
            {
                var t = line.Trim();
                if (string.IsNullOrEmpty(t)) continue;

                if (_questionPrefix.IsMatch(t))
                {
                    task.QuestionText = _questionPrefix.Replace(t, "").Trim();
                }
                else if (_answerPrefix.IsMatch(t) || t.StartsWith("*"))
                {
                    bool isCorrect = t.StartsWith("*");
                    var cleanLine = isCorrect ? t.Substring(1).Trim() : t;
                    var m = _answerPrefix.Match(cleanLine);
                    string label = m.Success ? m.Groups[1].Value.TrimEnd() : "";
                    string optionText = _answerPrefix.Replace(cleanLine, "").Replace("*", "").Trim();

                    task.Answers.Add(new AnswerOption
                    {
                        TestTaskId = task.Id,
                        Label = label,
                        OptionText = optionText,
                        IsCorrect = isCorrect,
                        OrderIndex = orderIdx++
                    });
                }
                else
                {
                    if (string.IsNullOrEmpty(task.QuestionText))
                        task.QuestionText = t;
                    else
                        task.QuestionText += " " + t;
                }
            }
            return task;
        }
    }
}