using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class ProfileControl : UserControl
    {
        private User currentUser;

        public ProfileControl() { InitializeComponent(); currentUser = null!; }

        public ProfileControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            refreshUser();
        }

        private void refreshUser()
        {
            using var db = new AppDbContext();
            var u = db.Users.Include(x => x.Role).First(x => x.UserId == currentUser.UserId);
            currentUser = u;

            fullNameText.Text = $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim();
            emailText.Text    = $"Email: {u.Email}";
            phoneText.Text    = $"Телефон: {u.Phone ?? "не указан"}";
            roleText.Text     = $"Роль: {u.Role.RoleName}";
            balanceText.Text  = $"{u.Balance:N2} ₽";
        }

        private async void onTopupClick(object? sender, RoutedEventArgs e)
        {
            topupError.IsVisible = false;
            var card   = cardBox.Text?.Trim() ?? "";
            var amtStr = amountBox.Text?.Trim() ?? "";

            if (card.Length != 16 || !long.TryParse(card, out _))
            {
                topupError.Text = "Введите корректный номер карты (16 цифр).";
                topupError.IsVisible = true;
                return;
            }

            if (!decimal.TryParse(amtStr, out var amount) || amount <= 0)
            {
                topupError.Text = "Введите корректную сумму.";
                topupError.IsVisible = true;
                return;
            }

            using var db = new AppDbContext();
            var u = await db.Users.FirstAsync(x => x.UserId == currentUser.UserId);
            u.Balance += amount;
            await db.SaveChangesAsync();

            cardBox.Text   = "";
            amountBox.Text = "";
            refreshUser();
        }
    }
}
