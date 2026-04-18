using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace LavkaMatie.Views
{
    public partial class LoginWindow : Window
    {
        public User? LoggedInUser { get; private set; }
        public bool GoingToRegister { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            loadLogo();
        }

        private void loadLogo()
        {
            var basePath = System.AppDomain.CurrentDomain.BaseDirectory;
            var path = System.IO.Path.Combine(basePath, "Photos", "Logo", "Logo.png");
            if (System.IO.File.Exists(path))
                logoImage.Source = new Bitmap(path);
        }

        private void onTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }

        private void onMinimizeClick(object? sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private async void onCloseClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new ConfirmDialog("Выйти из приложения?");
            var result = await dialog.ShowDialog<bool>(this);
            if (result) Close();
        }

        private async void onLoginClick(object? sender, RoutedEventArgs e)
        {
            errorText.IsVisible = false;

            var email = emailBox.Text?.Trim() ?? "";
            var password = passwordBox.Text ?? "";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                errorText.Text = "Введите email и пароль.";
                errorText.IsVisible = true;
                return;
            }

            using var db = new AppDbContext();
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordText == password && u.IsActive);

            if (user == null)
            {
                errorText.Text = "Неверный email или пароль.";
                errorText.IsVisible = true;
                return;
            }

            LoggedInUser = user;
            Close(true);
        }

        private void onRegisterClick(object? sender, RoutedEventArgs e)
        {
            GoingToRegister = true;
            var reg = new RegisterWindow();
            reg.Show();
            Close();
        }
    }
}
