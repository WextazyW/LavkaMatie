using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace LavkaMatie.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void onTitleBarPointerPressed(object? sender, PointerPressedEventArgs e) => BeginMoveDrag(e);
        private void onMinimizeClick(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private async void onCloseClick(object? sender, RoutedEventArgs e)
        {
            var d = new ConfirmDialog("Закрыть приложение?");
            if (await d.ShowDialog<bool>(this)) Close();
        }

        private void onBackToLoginClick(object? sender, RoutedEventArgs e)
        {
            reopenLogin();
        }

        private async void onRegisterClick(object? sender, RoutedEventArgs e)
        {
            errorText.IsVisible = false;

            var lastName   = lastNameBox.Text?.Trim() ?? "";
            var firstName  = firstNameBox.Text?.Trim() ?? "";
            var middleName = middleNameBox.Text?.Trim();
            var email      = emailBox.Text?.Trim() ?? "";
            var phone      = phoneBox.Text?.Trim();
            var password   = passwordBox.Text ?? "";
            var password2  = password2Box.Text ?? "";

            if (string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                errorText.Text = "Заполните обязательные поля.";
                errorText.IsVisible = true;
                return;
            }

            if (password != password2)
            {
                errorText.Text = "Пароли не совпадают.";
                errorText.IsVisible = true;
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (await db.Users.AnyAsync(u => u.Email == email))
                {
                    errorText.Text = "Пользователь с таким email уже существует.";
                    errorText.IsVisible = true;
                    return;
                }

                var clientRole = await db.Roles.FirstOrDefaultAsync(r => r.RoleName == "Клиент");
                if (clientRole == null)
                {
                    errorText.Text = "Ошибка конфигурации: роль «Клиент» не найдена в базе данных.";
                    errorText.IsVisible = true;
                    return;
                }

                var user = new User
                {
                    RoleId       = clientRole.RoleId,
                    LastName     = lastName,
                    FirstName    = firstName,
                    MiddleName   = string.IsNullOrEmpty(middleName) ? null : middleName,
                    Email        = email,
                    Phone        = string.IsNullOrEmpty(phone) ? null : phone,
                    PasswordText = password,
                    Balance      = 0,
                    IsActive     = true
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();

                reopenLogin();
            }
            catch (Exception ex)
            {
                errorText.Text = $"Ошибка при регистрации: {ex.Message}";
                errorText.IsVisible = true;
            }
        }

        private void reopenLogin()
        {
            if (Avalonia.Application.Current?.ApplicationLifetime
                is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var loginWindow = new LoginWindow();
                desktop.MainWindow = loginWindow;

                loginWindow.Closed += (s, e) =>
                {
                    if (loginWindow.LoggedInUser != null)
                    {
                        var main = new MainWindow(loginWindow.LoggedInUser!);
                        desktop.MainWindow = main;
                        main.Closed += (_, _) =>
                        {
                            // После выхода из главного окна — снова логин
                            // (App.showLogin не доступен напрямую, поэтому шатдаун)
                            desktop.Shutdown();
                        };
                        main.Show();
                    }
                    else if (!loginWindow.GoingToRegister)
                    {
                        desktop.Shutdown();
                    }
                };

                loginWindow.Show();
            }

            Close();
        }
    }
}
