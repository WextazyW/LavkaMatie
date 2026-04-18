using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class AdminUsersControl : UserControl
    {
        private long? editingUserId = null;
        private bool sortAsc = true;
        private List<User> allUsers = new();

        public AdminUsersControl() { InitializeComponent(); }

        public AdminUsersControl(User user)
        {
            InitializeComponent();
            loadCombos();
            loadUsers();
        }

        private void loadCombos()
        {
            using var db = new AppDbContext();

            roleCombo.Items.Clear();
            foreach (var r in db.Roles.OrderBy(r => r.RoleName))
                roleCombo.Items.Add(new ComboBoxItem { Content = r.RoleName, Tag = r.RoleId });

            levelCombo.Items.Clear();
            levelCombo.Items.Add(new ComboBoxItem { Content = "— не применимо —", Tag = (long?)null });
            foreach (var l in db.QualificationLevels.OrderBy(l => l.LevelRank))
                levelCombo.Items.Add(new ComboBoxItem { Content = l.LevelName, Tag = l.LevelId });
            levelCombo.SelectedIndex = 0;
        }

        public void loadUsers()
        {
            using var db = new AppDbContext();
            allUsers = db.Users.Include(u => u.Role).ToList();
            applyFilter();
        }

        private void applyFilter()
        {
            var search = searchBox.Text?.Trim().ToLower() ?? "";
            var filtered = allUsers
                .Where(u => string.IsNullOrEmpty(search) ||
                            $"{u.LastName} {u.FirstName}".ToLower().Contains(search) ||
                            u.Email.ToLower().Contains(search))
                .ToList();

            filtered = sortAsc
                ? filtered.OrderBy(u => u.LastName).ToList()
                : filtered.OrderByDescending(u => u.LastName).ToList();

            usersList.ItemsSource = filtered.Select(u => new
            {
                u.UserId,
                FullName  = $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim(),
                u.Email,
                RoleName  = u.Role.RoleName,
                StatusStr = u.IsActive ? "Активен" : "Заблокирован"
            }).ToList();
        }

        private void onSearchChanged(object? sender, TextChangedEventArgs e) => applyFilter();

        private void onSortClick(object? sender, RoutedEventArgs e)
        {
            sortAsc = !sortAsc;
            applyFilter();
        }

        private void onAddStaffClick(object? sender, RoutedEventArgs e)
        {
            editingUserId  = null;
            formTitle.Text = "Добавить сотрудника";
            clearForm();
            for (int i = 0; i < roleCombo.Items.Count; i++)
                if (roleCombo.Items[i] is ComboBoxItem ci && ci.Content?.ToString() == "Мастер")
                { roleCombo.SelectedIndex = i; break; }
            isActiveCheck.IsChecked = true;
        }

        private void onEditClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is long userId)
                openEditForm(userId);
        }

        private void openEditForm(long userId)
        {
            editingUserId       = userId;
            formTitle.Text      = "Редактировать пользователя";
            formError.IsVisible = false;

            using var db = new AppDbContext();
            var u = db.Users.Include(x => x.Role).First(x => x.UserId == userId);

            lastNameBox.Text        = u.LastName;
            firstNameBox.Text       = u.FirstName;
            middleBox.Text          = u.MiddleName ?? "";
            emailBox.Text           = u.Email;
            phoneBox.Text           = u.Phone ?? "";
            passwordBox.Text        = u.PasswordText;
            isActiveCheck.IsChecked = u.IsActive;

            for (int i = 0; i < roleCombo.Items.Count; i++)
                if (roleCombo.Items[i] is ComboBoxItem ci && (long)ci.Tag! == u.RoleId)
                { roleCombo.SelectedIndex = i; break; }

            levelCombo.SelectedIndex = 0;
            if (u.QualificationLevelId != null)
                for (int i = 0; i < levelCombo.Items.Count; i++)
                    if (levelCombo.Items[i] is ComboBoxItem ci && ci.Tag is long lid && lid == u.QualificationLevelId)
                    { levelCombo.SelectedIndex = i; break; }
        }

        private async void onSaveClick(object? sender, RoutedEventArgs e)
        {
            formError.IsVisible = false;

            var lastName  = lastNameBox.Text?.Trim() ?? "";
            var firstName = firstNameBox.Text?.Trim() ?? "";
            var email     = emailBox.Text?.Trim() ?? "";
            var password  = passwordBox.Text ?? "";

            if (string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            { formError.Text = "Заполните обязательные поля."; formError.IsVisible = true; return; }

            if (roleCombo.SelectedItem is not ComboBoxItem roleItem)
            { formError.Text = "Выберите роль."; formError.IsVisible = true; return; }

            var roleId  = (long)roleItem.Tag!;
            long? levelId = null;
            if (levelCombo.SelectedItem is ComboBoxItem lvlItem && lvlItem.Tag is long lid)
                levelId = lid;

            using var db = new AppDbContext();

            if (editingUserId == null)
            {
                if (await db.Users.AnyAsync(u => u.Email == email))
                { formError.Text = "Email уже занят."; formError.IsVisible = true; return; }

                db.Users.Add(new User
                {
                    LastName             = lastName,
                    FirstName            = firstName,
                    MiddleName           = string.IsNullOrEmpty(middleBox.Text) ? null : middleBox.Text.Trim(),
                    Email                = email,
                    Phone                = string.IsNullOrEmpty(phoneBox.Text) ? null : phoneBox.Text.Trim(),
                    PasswordText         = password,
                    RoleId               = roleId,
                    QualificationLevelId = levelId,
                    IsActive             = isActiveCheck.IsChecked ?? true,
                    Balance              = 0
                });
            }
            else
            {
                var u = await db.Users.FirstAsync(x => x.UserId == editingUserId);
                u.LastName             = lastName;
                u.FirstName            = firstName;
                u.MiddleName           = string.IsNullOrEmpty(middleBox.Text) ? null : middleBox.Text.Trim();
                u.Email                = email;
                u.Phone                = string.IsNullOrEmpty(phoneBox.Text) ? null : phoneBox.Text.Trim();
                u.PasswordText         = password;
                u.RoleId               = roleId;
                u.QualificationLevelId = levelId;
                u.IsActive             = isActiveCheck.IsChecked ?? true;
            }

            await db.SaveChangesAsync();
            loadUsers();
            clearForm();
        }

        private void onCancelClick(object? sender, RoutedEventArgs e) => clearForm();

        private void clearForm()
        {
            editingUserId    = null;
            formTitle.Text   = "Выберите пользователя";
            lastNameBox.Text = firstNameBox.Text = middleBox.Text =
            emailBox.Text    = phoneBox.Text     = passwordBox.Text = "";
            roleCombo.SelectedIndex  = -1;
            levelCombo.SelectedIndex = 0;
            isActiveCheck.IsChecked  = true;
            formError.IsVisible      = false;
        }
    }
}
