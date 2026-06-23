using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Windows.Input;
using kursach.Algorithms;
using kursach.Helpers;
using kursach.Models;
using kursach.Services;

namespace kursach.ViewModels
{
    public class TestTaskListViewModel : BaseViewModel
    {
        private readonly JsonDataService _data;
        private readonly AuthService _auth;
        private readonly LogService _log;
        private readonly FormattingService _formatter;

        private List<TestTask> _allTasks = new();
        private HashSet<string> _topicSet = new();
        private Stack<string> _undoStack = new();

        public ObservableCollection<TestTask> DisplayedTasks { get; } = new();

        private string _searchText = "";
        private string _filterTopic = "";
        private string _filterDifficulty = "";
        private string _sortBy = "CreatedAt";

        public string SearchText { get => _searchText; set { SetField(ref _searchText, value); ApplyFilter(); } }
        public string FilterTopic { get => _filterTopic; set { SetField(ref _filterTopic, value); ApplyFilter(); } }
        public string FilterDifficulty { get => _filterDifficulty; set { SetField(ref _filterDifficulty, value); ApplyFilter(); } }
        public string SortBy { get => _sortBy; set { SetField(ref _sortBy, value); ApplyFilter(); } }

        private TestTask? _selected;
        public TestTask? SelectedTask { get => _selected; set => SetField(ref _selected, value); }

        public List<string> TopicList => _topicSet.OrderBy(x => x).ToList();

        public ICommand DeleteCommand { get; }
        public ICommand SortByTopicCommand { get; }
        public ICommand SortByDifficultyCommand { get; }
        public ICommand SortByLengthCommand { get; }
        public ICommand SortByErrorsCommand { get; }
        public ICommand UndoCommand { get; }

        public TestTaskListViewModel(JsonDataService data, AuthService auth, LogService log, FormattingService formatter)
        {
            _data = data;
            _auth = auth;
            _log = log;
            _formatter = formatter;

            DeleteCommand = new RelayCommand(DeleteSelected, _ => SelectedTask != null);
            SortByTopicCommand = new RelayCommand(_ => { SortBy = "Topic"; });
            SortByDifficultyCommand = new RelayCommand(_ => { SortBy = "Difficulty"; });
            SortByLengthCommand = new RelayCommand(_ => { SortBy = "Length"; });
            SortByErrorsCommand = new RelayCommand(_ => { SortBy = "Errors"; });
            UndoCommand = new RelayCommand(UndoLast, _ => _undoStack.Count > 0);

            Load();
        }

        public void Load()
        {
            _allTasks = _data.LoadTasks();
            _topicSet = new HashSet<string>(_allTasks.Select(t => t.TopicId).Where(t => !string.IsNullOrEmpty(t))!);
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var f = _allTasks.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(FilterTopic))
                f = f.Where(t => t.TopicId == FilterTopic);

            if (!string.IsNullOrWhiteSpace(FilterDifficulty) && Enum.TryParse<DifficultyLevel>(FilterDifficulty, out var d))
                f = f.Where(t => t.DifficultyLevel == d);

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                f = SearchText.Length > 3
                    ? Levenshtein.FuzzySearch(f.ToList(), SearchText)
                    : f.Where(t => (t.QuestionText != null && t.QuestionText.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) || t.Id == SearchText);
            }

            var list = f.ToList();
            list = SortBy switch
            {
                "Topic" => QuickSort.ByTopic(list),
                "Difficulty" => QuickSort.ByDifficulty(list),
                "Length" => QuickSort.ByQuestionLength(list),
                "Errors" => QuickSort.ByErrorCount(list),
                _ => list.OrderByDescending(t => t.CreatedAt).ToList()
            };

            DisplayedTasks.Clear();
            foreach (var t in list)
                DisplayedTasks.Add(t);

            OnPropertyChanged(nameof(TopicList));
        }

        private void DeleteSelected(object? _)
        {
            if (SelectedTask == null) return;

            _undoStack.Push(JsonSerializer.Serialize(SelectedTask));
            _allTasks.Remove(SelectedTask);
            _data.SaveTasks(_allTasks);

            if (_auth.CurrentUser != null)
            {
                _log.Log(_auth.CurrentUser.Id, "DeleteTask", $"Id={SelectedTask.Id}");
            }

            ApplyFilter();
        }

        private void UndoLast(object? _)
        {
            if (_undoStack.Count == 0) return;

            var task = JsonSerializer.Deserialize<TestTask>(_undoStack.Pop());
            if (task != null)
            {
                _allTasks.Add(task);
                _data.SaveTasks(_allTasks);
                ApplyFilter();
            }
        }

        public void Save(TestTask task)
        {
            if (task == null) return;

            var ex = _allTasks.FirstOrDefault(t => t.Id == task.Id);
            if (ex != null) _allTasks.Remove(ex);

            _allTasks.Add(task);
            _data.SaveTasks(_allTasks);

            if (!string.IsNullOrEmpty(task.TopicId))
                _topicSet.Add(task.TopicId);

            if (_auth.CurrentUser != null)
            {
                _log.Log(_auth.CurrentUser.Id, ex != null ? "EditTask" : "CreateTask", $"Id={task.Id}");
            }

            ApplyFilter();
        }
    }
}