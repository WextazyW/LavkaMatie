using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class ReviewControl : UserControl
    {
        private User currentUser;

        public ReviewControl() { InitializeComponent(); currentUser = null!; }

        public ReviewControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadTargets();
            loadReviews();
        }

        private void loadTargets()
        {
            targetCombo.Items.Clear();
            using var db = new AppDbContext();

            if (radioService.IsChecked == true)
            {
                var services = db.Services.Where(s => s.IsActive).OrderBy(s => s.ServiceName).ToList();
                foreach (var s in services)
                    targetCombo.Items.Add(new ComboBoxItem { Content = s.ServiceName, Tag = ("service", s.ServiceId) });
            }
            else
            {
                var masters = db.Users.Include(u => u.Role)
                    .Where(u => u.Role.RoleName == "Мастер" && u.IsActive)
                    .OrderBy(u => u.LastName).ToList();
                foreach (var m in masters)
                    targetCombo.Items.Add(new ComboBoxItem
                    {
                        Content = $"{m.LastName} {m.FirstName}",
                        Tag = ("master", m.UserId)
                    });
            }
        }

        private void onTypeChanged(object? sender, RoutedEventArgs e) => loadTargets();

        private async void onSubmitClick(object? sender, RoutedEventArgs e)
        {
            reviewError.IsVisible   = false;
            reviewSuccess.IsVisible = false;

            if (targetCombo.SelectedItem is not ComboBoxItem item)
            {
                reviewError.Text = "Выберите услугу или мастера.";
                reviewError.IsVisible = true;
                return;
            }

            var (type, id) = ((string, long))item.Tag!;
            var rating = (short)(ratingCombo.SelectedIndex + 1);
            var text   = reviewTextBox.Text?.Trim();

            using var db = new AppDbContext();
            var review = new Review
            {
                AuthorUserId = currentUser.UserId,
                ServiceId    = type == "service" ? id : null,
                MasterUserId = type == "master"  ? id : null,
                Rating       = rating,
                ReviewText   = text
            };

            db.Reviews.Add(review);
            await db.SaveChangesAsync();

            reviewTextBox.Text      = "";
            reviewSuccess.Text      = "Отзыв отправлен!";
            reviewSuccess.IsVisible = true;
            loadReviews();
        }

        private void loadReviews()
        {
            using var db = new AppDbContext();
            var list = db.Reviews
                .Include(r => r.Service)
                .Include(r => r.MasterUser)
                .Include(r => r.AuthorUser)
                .Where(r => r.AuthorUserId == currentUser.UserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList()
                .Select(r => new
                {
                    Target     = r.ServiceId != null ? $"Услуга: {r.Service!.ServiceName}" : $"Мастер: {r.MasterUser!.LastName} {r.MasterUser.FirstName}",
                    RatingStr  = new string('★', r.Rating) + new string('☆', 5 - r.Rating),
                    ReviewText = r.ReviewText ?? "",
                    DateStr    = r.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();

            reviewsList.ItemsSource = list;
        }
    }
}
