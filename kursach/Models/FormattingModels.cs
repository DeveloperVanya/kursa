using System;
using System.Collections.Generic;

namespace kursach.Models
{
    public class FormattingTemplate
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Default";
        public string QuestionPrefixStyle { get; set; } = "1.";
        public string AnswerLabelStyle { get; set; } = "A)";
        public int IndentSize { get; set; } = 4;
        public double LineSpacing { get; set; } = 1.0;
        public int MaxQuestionLength { get; set; } = 300;
        public int MinAnswerCount { get; set; } = 2;
        public bool IsDefault { get; set; }
    }

    public class FormattingSession
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = "";
        public string TemplateId { get; set; } = "";
        public DateTime StartedAt { get; set; } = DateTime.Now;
        public DateTime? FinishedAt { get; set; }
        public int TasksProcessedCount { get; set; }
        public int ErrorsFoundCount { get; set; }
        public int AutoCorrectionsCount { get; set; }
    }

    public class ExportRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = "";
        public string Format { get; set; } = "";
        public int TaskCount { get; set; }
        public DateTime ExportedAt { get; set; } = DateTime.Now;
        public string FilePath { get; set; } = "";
    }

    public class ActionLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = "";
        public string Action { get; set; } = "";
        public string Details { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class FormattingResult
    {
        public string TaskId { get; set; } = "";
        public int Corrections { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public double QualityIndex { get; set; }
        public string FormattedPreview { get; set; } = "";
    }
}