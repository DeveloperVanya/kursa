using System;
using System.Windows;
using kursach.Services;
using kursach.ViewModels;
using kursach.Views;

namespace kursach
{
    public partial class App : Application
    {
        private JsonDataService? _dataService;
        private AuthService? _authService;
        private LogService? _logService;
        private FormattingService? _formattingService;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;

                _dataService = new JsonDataService();
                _authService = new AuthService(_dataService);
                _logService = new LogService(_dataService);
                _formattingService = new FormattingService();

                var loginVM = new LoginViewModel(_authService);
                var loginWindow = new LoginWindow(loginVM);

                bool? loginResult = loginWindow.ShowDialog();

                if (loginResult == true)
                {
                    var mainVM = new TestTaskListViewModel(
                        _dataService,
                        _authService,
                        _logService,
                        _formattingService
                    );

                    var mainWindow = new MainWindow(
                        mainVM,
                        _dataService,
                        _authService,
                        _formattingService
                    );

                    MainWindow = mainWindow;
                    ShutdownMode = ShutdownMode.OnMainWindowClose;

                    mainWindow.Show();
                }
                else
                {
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Сталася помилка під час запуску програми:\n\n" + ex.Message,
                    "Помилка запуску",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                Shutdown();
            }
        }
    }
}