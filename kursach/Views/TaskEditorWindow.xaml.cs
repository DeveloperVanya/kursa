using System.Windows;
using kursach.ViewModels;

namespace kursach.Views
{
    public partial class TaskEditorWindow : Window
    {
        public TaskEditorWindow(TaskEditorViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}