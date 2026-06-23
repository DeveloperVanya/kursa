using System;
using System.Collections.Generic;

namespace kursach.Models
{
    public enum DifficultyLevel { Easy, Medium, Hard }
    public enum QuestionType { SingleChoice, MultipleChoice, TrueFalse }
    public enum FormattingStatus { NotChecked, Valid, HasErrors, NeedsReview }

    public class AnswerOption
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string TestTaskId { get; set; } = "";
        public string Label { get; set; } = "";
        public string OptionText { get; set; } = "";
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }

    public class TestTask
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string QuestionText { get; set; } = "";
        public string SourceText { get; set; } = "";
        public string TopicId { get; set; } = "";
        public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;
        public QuestionType QuestionType { get; set; } = QuestionType.SingleChoice;
        public FormattingStatus FormattingStatus { get; set; } = FormattingStatus.NotChecked;
        public bool IsActive { get; set; } = true;
        public string AuthorId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public List<AnswerOption> Answers { get; set; } = new List<AnswerOption>();
        public List<string> Tags { get; set; } = new List<string>();
        public int FormattingErrorCount { get; set; }
        public double QualityIndex { get; set; }
    }

    public class Topic
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
    }
}