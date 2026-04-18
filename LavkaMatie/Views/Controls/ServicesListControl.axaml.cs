using Avalonia.Controls;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class ServicesListControl : UserControl
    {
        private const int pageSize = 3;
        private int currentPage = 1;
        private List<Service> allServices = new();
        private List<Service> filteredServices = new();
        private long? selectedCollectionId = null;
        private long? selectedDirectionId = null;

        public ServicesListControl()
        {
            InitializeComponent();
            loadCollections();
            loadServices();
        }

        public ServicesListControl(User user)
        {
            InitializeComponent();
            loadCollections();
            loadServices();
        }

        private void loadCollections()
        {
            using var db = new AppDbContext();
            var collections = db.Collections.OrderBy(c => c.CollectionName).ToList();

            collectionFilter.Items.Clear();
            collectionFilter.Items.Add(new ComboBoxItem { Content = "Все коллекции", Tag = (long?)null });
            foreach (var c in collections)
                collectionFilter.Items.Add(new ComboBoxItem { Content = c.CollectionName, Tag = c.CollectionId });

            collectionFilter.SelectedIndex = 0;
        }

        public void loadServices(long? directionId = null)
        {
            selectedDirectionId = directionId;

            using var db = new AppDbContext();
            allServices = db.Services
                .Include(s => s.Direction)
                .Include(s => s.MasterServices).ThenInclude(ms => ms.MasterUser)
                .Include(s => s.ServiceCollections)
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToList();

            applyFilters();
        }

        private void applyFilters()
        {
            var search = searchBox.Text?.Trim().ToLower() ?? "";

            filteredServices = allServices
                .Where(s =>
                    (selectedDirectionId == null || s.DirectionId == selectedDirectionId) &&
                    (string.IsNullOrEmpty(search) || s.ServiceName.ToLower().Contains(search)) &&
                    (selectedCollectionId == null ||
                     s.ServiceCollections.Any(sc => sc.CollectionId == selectedCollectionId)))
                .ToList();

            currentPage = 1;
            renderPage();
        }

        private void renderPage()
        {
            cardsList.Children.Clear();

            var total = filteredServices.Count;
            var totalPages = total == 0 ? 1 : (total + pageSize - 1) / pageSize;
            if (currentPage > totalPages) currentPage = totalPages;

            var pageItems = filteredServices
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            foreach (var service in pageItems)
            {
                var masterName = service.MasterServices
                    .Where(ms => ms.IsActive)
                    .Select(ms => $"{ms.MasterUser.LastName} {ms.MasterUser.FirstName}")
                    .FirstOrDefault() ?? "";

                var card = new ServiceCardControl();
                card.setService(service, masterName);
                cardsList.Children.Add(card);
            }

            var from = total == 0 ? 0 : (currentPage - 1) * pageSize + 1;
            var to = System.Math.Min(currentPage * pageSize, total);
            pageInfo.Text = $"{from}–{to} из {total}";

            prevBtn.IsEnabled = currentPage > 1;
            nextBtn.IsEnabled = currentPage < totalPages;
        }

        private void onSearchChanged(object? sender, TextChangedEventArgs e) => applyFilters();

        private void onCollectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (collectionFilter.SelectedItem is ComboBoxItem item)
                selectedCollectionId = item.Tag as long?;
            applyFilters();
        }

        private void onPrevPage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (currentPage > 1) { currentPage--; renderPage(); }
        }

        private void onNextPage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var totalPages = (filteredServices.Count + pageSize - 1) / pageSize;
            if (currentPage < totalPages) { currentPage++; renderPage(); }
        }
    }
}
