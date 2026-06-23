using System.Windows;
using kursach.ViewModels;

namespace kursach.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow(LoginViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.LoginSucceeded += OnLoginSucceeded;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Login(PasswordBox.Password);
        }

        private void OnLoginSucceeded()
        {
            DialogResult = true;
            Close();
        }
    }
}