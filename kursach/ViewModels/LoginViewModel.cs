using System;
using System.Windows.Input;
using kursach.Helpers;
using kursach.Services;

namespace kursach.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        private string _username = string.Empty;
        private string _error = string.Empty;

        public string Username
        {
            get => _username;
            set => SetField(ref _username, value);
        }

        public string Error
        {
            get => _error;
            set => SetField(ref _error, value);
        }

        public ICommand LoginCommand { get; }

        public event Action? LoginSucceeded;

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;

            LoginCommand = new RelayCommand(parameter =>
            {
                string password = parameter as string ?? string.Empty;
                Login(password);
            });
        }

        public void Login(string password)
        {
            Error = string.Empty;

            string username = Username.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                Error = "Введіть логін.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Error = "Введіть пароль.";
                return;
            }

            bool isLoggedIn = _auth.Login(username, password);

            if (isLoggedIn)
            {
                LoginSucceeded?.Invoke();
            }
            else
            {
                Error = "Невірний логін або пароль.";
            }
        }
    }
}