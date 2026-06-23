using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;
using kursach.Models;
using kursach.Services;
using kursach.ViewModels;

namespace kursach.Views
{
    public partial class MainWindow : Window
    {
        private readonly TestTaskListViewModel _vm;
        private readonly AuthService _authService;
        private readonly FormattingService _formattingService;

        public MainWindow(
            TestTaskListViewModel viewModel,
            JsonDataService dataService,
            AuthService authService,
            FormattingService formattingService)
        {
            InitializeComponent();

            _vm = viewModel;
            _authService = authService;
            _formattingService = formattingService;

            DataContext = _vm;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var editorVM = new TaskEditorViewModel(_formattingService, _authService);

            var editorWin = new TaskEditorWindow(editorVM)
            {
                Owner = this
            };

            editorVM.RequestSave += task =>
            {
                _vm.Save(task);
                editorWin.Close();
            };

            editorWin.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedTask == null)
            {
                MessageBox.Show(
                    "Виберіть завдання для редагування.",
                    "Увага",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            var editorVM = new TaskEditorViewModel(
                _vm.SelectedTask,
                _formattingService,
                _authService
            );

            var editorWin = new TaskEditorWindow(editorVM)
            {
                Owner = this
            };

            editorVM.RequestSave += task =>
            {
                _vm.Save(task);
                editorWin.Close();
            };

            editorWin.ShowDialog();
        }

        private void ExportTxt_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt",
                FileName = "test_tasks.txt"
            };

            if (sfd.ShowDialog() == true)
            {
                ExportVisibleTasks(tasks => new ExportService().ExportToTxt(tasks, sfd.FileName));
            }
        }

        private void ExportJson_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                FileName = "test_tasks.json"
            };

            if (sfd.ShowDialog() == true)
            {
                ExportVisibleTasks(tasks => new ExportService().ExportToJson(tasks, sfd.FileName));
            }
        }

        private void ExportGoogle_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "google_forms_tasks.csv"
            };

            if (sfd.ShowDialog() == true)
            {
                ExportVisibleTasks(tasks => new ExportService().ExportToGoogleForms(tasks, sfd.FileName));
            }
        }

        private void ExportVisibleTasks(Action<List<TestTask>> exportAction)
        {
            try
            {
                var tasks = new List<TestTask>(_vm.DisplayedTasks);

                if (tasks.Count == 0)
                {
                    MessageBox.Show(
                        "Немає завдань для експорту.",
                        "Інформація",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    return;
                }

                exportAction(tasks);

                MessageBox.Show(
                    "Експорт успішно завершено.",
                    "Інформація",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося виконати експорт:\n\n" + ex.Message,
                    "Помилка експорту",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }
}