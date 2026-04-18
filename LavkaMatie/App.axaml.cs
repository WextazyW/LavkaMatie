using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LavkaMatie.Views;

namespace LavkaMatie
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnExplicitShutdown;
                showLogin(desktop);
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void showLogin(IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = new LoginWindow();
            desktop.MainWindow = loginWindow;

            loginWindow.Closed += (s, e) =>
            {
                if (loginWindow.LoggedInUser != null)
                {
                    showMain(desktop, loginWindow);
                }
                else if (!loginWindow.GoingToRegister)
                {
                    desktop.Shutdown();
                }
            };

            loginWindow.Show();
        }

        private void showMain(IClassicDesktopStyleApplicationLifetime desktop, LoginWindow loginWindow)
        {
            var main = new MainWindow(loginWindow.LoggedInUser!);
            desktop.MainWindow = main;

            main.Closed += (s, e) =>
            {
                // После закрытия MainWindow показываем логин снова
                showLogin(desktop);
            };

            main.Show();
        }
    }
}
