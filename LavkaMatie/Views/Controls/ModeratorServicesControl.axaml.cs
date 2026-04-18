using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class ModeratorServicesControl : UserControl
    {
        private User currentUser;
        private long? editingServiceId = null;
        private bool sortAsc = true;
        private List<Service> allServices = new();

        public ModeratorServicesControl() { InitializeComponent(); currentUser = null!; }

        public ModeratorServicesControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadCombos();
            loadServices();
        }

        private void loadCombos()
        {
            using var db = new AppDbContext();

            directionCombo.Items.Clear();
            foreach (var d in db.Directions.OrderBy(d => d.DirectionName))
                directionCombo.Items.Add(new ComboBoxItem { Content = d.DirectionName, Tag = d.DirectionId });

            collectionsBox.Items.Clear();
            foreach (var c in db.Collections.OrderBy(c => c.CollectionName))
                collectionsBox.Items.Add(new ListBoxItem { Content = c.CollectionName, Tag = c.CollectionId });

            mastersBox.Items.Clear();
            foreach (var m in db.Users.Include(u => u.Role)
                         .Where(u => u.Role.RoleName == "Мастер" && u.IsActive)
                         .OrderBy(u => u.LastName))
                mastersBox.Items.Add(new ListBoxItem
                {
                    Content = $"{m.LastName} {m.FirstName}",
                    Tag     = m.UserId
                });
        }

        public void loadServices()
        {
            using var db = new AppDbContext();
            allServices = db.Services
                .Include(s => s.Direction)
                .Include(s => s.MasterServices)
                .Where(s => s.IsActive)
                .ToList();

            applyFilter();
        }

        private void applyFilter()
        {
            var search = searchBox.Text?.Trim().ToLower() ?? "";
            var filtered = allServices
                .Where(s => string.IsNullOrEmpty(search) || s.ServiceName.ToLower().Contains(search))
                .ToList();

            filtered = sortAsc
                ? filtered.OrderBy(s => s.ServiceName).ToList()
                : filtered.OrderByDescending(s => s.ServiceName).ToList();

            servicesList.ItemsSource = filtered.Select(s => new
            {
                s.ServiceId,
                s.ServiceName,
                DirectionName = s.Direction?.DirectionName ?? "",
                PriceStr      = $"{s.Price:N0} ₽",
                UpdatedStr    = $"Изменено: {s.UpdatedAt:dd.MM.yyyy HH:mm}"
            }).ToList();
        }

        private void onSearchChanged(object? sender, TextChangedEventArgs e) => applyFilter();

        private void onSortClick(object? sender, RoutedEventArgs e)
        {
            sortAsc = !sortAsc;
            applyFilter();
        }

        private void onAddClick(object? sender, RoutedEventArgs e)
        {
            editingServiceId = null;
            formTitle.Text   = "Добавить услугу";
            clearForm();
        }

        private void onServiceItemClick(object? sender, PointerPressedEventArgs e) { }

        private void onEditClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is long serviceId)
                openEditForm(serviceId);
        }

        private void openEditForm(long serviceId)
        {
            editingServiceId    = serviceId;
            formTitle.Text      = "Редактировать услугу";
            formError.IsVisible = false;

            using var db = new AppDbContext();
            var s = db.Services
                .Include(x => x.ServiceCollections)
                .Include(x => x.MasterServices)
                .First(x => x.ServiceId == serviceId);

            nameBox.Text     = s.ServiceName;
            descBox.Text     = s.Description ?? "";
            priceBox.Text    = s.Price.ToString();
            durationBox.Text = s.DurationMin.ToString();

            for (int i = 0; i < directionCombo.Items.Count; i++)
                if (directionCombo.Items[i] is ComboBoxItem ci && (long)ci.Tag! == s.DirectionId)
                { directionCombo.SelectedIndex = i; break; }

            collectionsBox.SelectedItems?.Clear();
            var collIds = s.ServiceCollections.Select(sc => sc.CollectionId).ToHashSet();
            foreach (var item in collectionsBox.Items.OfType<ListBoxItem>())
                if (collIds.Contains((long)item.Tag!))
                    collectionsBox.SelectedItems?.Add(item);

            mastersBox.SelectedItems?.Clear();
            var masterIds = s.MasterServices.Where(ms => ms.IsActive).Select(ms => ms.MasterUserId).ToHashSet();
            foreach (var item in mastersBox.Items.OfType<ListBoxItem>())
                if (masterIds.Contains((long)item.Tag!))
                    mastersBox.SelectedItems?.Add(item);
        }

        private async void onSaveClick(object? sender, RoutedEventArgs e)
        {
            formError.IsVisible = false;

            var name = nameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name))
            { formError.Text = "Введите название."; formError.IsVisible = true; return; }

            if (!decimal.TryParse(priceBox.Text, out var price) || price < 0)
            { formError.Text = "Введите корректную цену."; formError.IsVisible = true; return; }

            if (!int.TryParse(durationBox.Text, out var duration) || duration <= 0)
            { formError.Text = "Введите корректную длительность."; formError.IsVisible = true; return; }

            if (directionCombo.SelectedItem is not ComboBoxItem dirItem)
            { formError.Text = "Выберите направление."; formError.IsVisible = true; return; }

            var directionId = (long)dirItem.Tag!;
            var selectedCollIds = collectionsBox.SelectedItems?
                .OfType<ListBoxItem>().Select(i => (long)i.Tag!).ToList() ?? new();
            var selectedMasterIds = mastersBox.SelectedItems?
                .OfType<ListBoxItem>().Select(i => (long)i.Tag!).ToList() ?? new();

            using var db = new AppDbContext();

            if (editingServiceId == null)
            {
                var service = new Service
                {
                    ServiceName = name,
                    Description = descBox.Text?.Trim(),
                    Price       = price,
                    DurationMin = duration,
                    DirectionId = directionId,
                    IsActive    = true,
                    UpdatedBy   = currentUser.UserId
                };
                db.Services.Add(service);
                await db.SaveChangesAsync();

                foreach (var cid in selectedCollIds)
                    db.ServiceCollections.Add(new ServiceCollection { ServiceId = service.ServiceId, CollectionId = cid });
                foreach (var mid in selectedMasterIds)
                    db.MasterServices.Add(new MasterService { ServiceId = service.ServiceId, MasterUserId = mid, IsActive = true });
            }
            else
            {
                var service = await db.Services
                    .Include(s => s.ServiceCollections)
                    .Include(s => s.MasterServices)
                    .FirstAsync(s => s.ServiceId == editingServiceId);

                service.ServiceName = name;
                service.Description = descBox.Text?.Trim();
                service.Price       = price;
                service.DurationMin = duration;
                service.DirectionId = directionId;
                service.UpdatedAt   = DateTime.UtcNow;
                service.UpdatedBy   = currentUser.UserId;

                db.ServiceCollections.RemoveRange(service.ServiceCollections);
                foreach (var cid in selectedCollIds)
                    db.ServiceCollections.Add(new ServiceCollection { ServiceId = service.ServiceId, CollectionId = cid });

                foreach (var ms in service.MasterServices) ms.IsActive = false;
                foreach (var mid in selectedMasterIds)
                {
                    var existing = service.MasterServices.FirstOrDefault(ms => ms.MasterUserId == mid);
                    if (existing != null) existing.IsActive = true;
                    else db.MasterServices.Add(new MasterService { ServiceId = service.ServiceId, MasterUserId = mid, IsActive = true });
                }
            }

            await db.SaveChangesAsync();
            loadServices();
            clearForm();
        }

        private void onCancelClick(object? sender, RoutedEventArgs e) => clearForm();

        private void clearForm()
        {
            editingServiceId = null;
            formTitle.Text   = "Выберите услугу";
            nameBox.Text     = "";
            descBox.Text     = "";
            priceBox.Text    = "";
            durationBox.Text = "";
            directionCombo.SelectedIndex = -1;
            collectionsBox.SelectedItems?.Clear();
            mastersBox.SelectedItems?.Clear();
            formError.IsVisible = false;
        }
    }
}
