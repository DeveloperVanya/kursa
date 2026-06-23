using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using kursach.Helpers;
using kursach.Models;
using kursach.Services;

namespace kursach.ViewModels
{
    public class TaskEditorViewModel : BaseViewModel
    {
        private readonly FormattingService _formatter;
        private readonly AuthService _auth;
        private bool _isFormatting;

        private string _questionText = "";
        private string _sourceText = "";
        private string _topicId = "";
        private string _formattedPreview = "";
        private string _validationErrors = "";
        private DifficultyLevel _difficulty = DifficultyLevel.Medium;
        private QuestionType _questionType = QuestionType.SingleChoice;
        private FormattingStatus _formattingStatus = FormattingStatus.NotChecked;
        private double _qualityIndex = 100;

        public string Id { get; private set; } = Guid.NewGuid().ToString();

        public string QuestionText
        {
            get => _questionText;
            set { if (SetField(ref _questionText, value)) AutoFormat(); }
        }

        public string SourceText
        {
            get => _sourceText;
            set => SetField(ref _sourceText, value);
        }

        public string TopicId
        {
            get => _topicId;
            set => SetField(ref _topicId, value);
        }

        public string FormattedPreview
        {
            get => _formattedPreview;
            set => SetField(ref _formattedPreview, value);
        }

        public string ValidationErrors
        {
            get => _validationErrors;
            set => SetField(ref _validationErrors, value);
        }

        public DifficultyLevel DifficultyLevel
        {
            get => _difficulty;
            set => SetField(ref _difficulty, value);
        }

        public QuestionType QuestionType
        {
            get => _questionType;
            set { if (SetField(ref _questionType, value)) AutoFormat(); }
        }

        public FormattingStatus FormattingStatus
        {
            get => _formattingStatus;
            set => SetField(ref _formattingStatus, value);
        }

        public double QualityIndex
        {
            get => _qualityIndex;
            set => SetField(ref _qualityIndex, value);
        }

        public ObservableCollection<AnswerOption> Answers { get; } = new();

        public ICommand AddAnswerCommand { get; }
        public ICommand RemoveAnswerCommand { get; }
        public ICommand ParseTextCommand { get; }
        public ICommand SaveCommand { get; }

        public event Action<TestTask>? RequestSave;

        public TaskEditorViewModel(FormattingService formatter, AuthService auth)
        {
            _formatter = formatter;
            _auth = auth;

            AddAnswerCommand = new RelayCommand(_ => AddNewAnswer());
            RemoveAnswerCommand = new RelayCommand(p => RemoveAnswer(p as AnswerOption), p => p is AnswerOption);
            ParseTextCommand = new RelayCommand(_ => ParseFromRawText());
            SaveCommand = new RelayCommand(_ => ExecuteSave());

            AddNewAnswer();
            AddNewAnswer();
        }

        public TaskEditorViewModel(TestTask task, FormattingService formatter, AuthService auth) : this(formatter, auth)
        {
            Id = task.Id;
            _questionText = task.QuestionText;
            _sourceText = task.SourceText;
            _topicId = task.TopicId;
            _difficulty = task.DifficultyLevel;
            _questionType = task.QuestionType;
            _formattingStatus = task.FormattingStatus;
            _qualityIndex = task.QualityIndex;

            Answers.Clear();
            foreach (var ans in task.Answers.OrderBy(a => a.OrderIndex))
            {
                Answers.Add(new AnswerOption
                {
                    Id = ans.Id,
                    TestTaskId = ans.TestTaskId,
                    Label = ans.Label,
                    OptionText = ans.OptionText,
                    IsCorrect = ans.IsCorrect,
                    OrderIndex = ans.OrderIndex
                });
            }
            AutoFormat();
        }

        private void AddNewAnswer()
        {
            Answers.Add(new AnswerOption
            {
                TestTaskId = Id,
                OrderIndex = Answers.Count,
                Label = $"{(char)('A' + Answers.Count)})"
            });
            AutoFormat();
        }

        private void RemoveAnswer(AnswerOption? ans)
        {
            if (ans == null) return;
            Answers.Remove(ans);

            for (int i = 0; i < Answers.Count; i++)
            {
                Answers[i].OrderIndex = i;
                Answers[i].Label = $"{(char)('A' + i)})";
            }
            AutoFormat();
        }

        private void ParseFromRawText()
        {
            if (string.IsNullOrWhiteSpace(SourceText)) return;

            string currentAuthor = _auth.CurrentUser?.Id ?? "system";
            var parsed = _formatter.ParseFromText(SourceText, currentAuthor);

            if (parsed != null)
            {
                _questionText = parsed.QuestionText;
                OnPropertyChanged(nameof(QuestionText));
                Answers.Clear();
                foreach (var ans in parsed.Answers)
                {
                    Answers.Add(ans);
                }
                AutoFormat();
            }
        }

        private void AutoFormat()
        {
            if (_isFormatting) return;
            _isFormatting = true;

            try
            {
                var tempTask = new TestTask
                {
                    Id = Id,
                    QuestionText = QuestionText,
                    QuestionType = QuestionType,
                    Answers = Answers.ToList()
                };

                var template = new FormattingTemplate();
                var result = _formatter.Format(tempTask, template);

                FormattedPreview = result.FormattedPreview;
                FormattingStatus = tempTask.FormattingStatus;
                QualityIndex = result.QualityIndex;
                ValidationErrors = result.Errors.Count > 0
                    ? string.Join(Environment.NewLine, result.Errors.Select(e => "• " + e))
                    : "Помилок не виявлено. Структура коректна.";

                for (int i = 0; i < Answers.Count; i++)
                {
                    if (i < tempTask.Answers.Count)
                    {
                        Answers[i].Label = tempTask.Answers[i].Label;
                        Answers[i].OptionText = tempTask.Answers[i].OptionText;
                    }
                }
            }
            finally
            {
                _isFormatting = false;
            }
        }

        private void ExecuteSave()
        {
            var finalTask = new TestTask
            {
                Id = Id,
                QuestionText = QuestionText,
                SourceText = SourceText,
                TopicId = TopicId,
                DifficultyLevel = DifficultyLevel,
                QuestionType = QuestionType,
                FormattingStatus = FormattingStatus,
                FormattingErrorCount = Answers.Count < 2 ? 1 : 0,
                QualityIndex = QualityIndex,
                AuthorId = _auth.CurrentUser?.Id ?? "system",
                Answers = Answers.ToList(),
                UpdatedAt = DateTime.Now
            };

            _formatter.Format(finalTask, new FormattingTemplate());
            RequestSave?.Invoke(finalTask);
        }
    }
}