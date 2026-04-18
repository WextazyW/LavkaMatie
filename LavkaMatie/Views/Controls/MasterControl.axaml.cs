using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class MasterControl : UserControl
    {
        private User currentUser;

        public MasterControl() { InitializeComponent(); currentUser = null!; }

        public MasterControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadAppointments();
            loadLevels();
        }

        private void loadAppointments()
        {
            using var db = new AppDbContext();
            var list = db.Appointments
                .Include(a => a.MasterService).ThenInclude(ms => ms.Service)
                .Include(a => a.ClientUser)
                .Where(a => a.MasterService.MasterUserId == currentUser.UserId)
                .OrderBy(a => a.AppointmentAt)
                .ToList()
                .Select(a => new
                {
                    ServiceName = a.MasterService.Service.ServiceName,
                    ClientName  = $"Клиент: {a.ClientUser.LastName} {a.ClientUser.FirstName}",
                    DateStr     = $"Дата: {a.AppointmentAt:dd.MM.yyyy HH:mm}",
                    QueueStr    = $"Номер в очереди: {a.QueueNumber}",
                    StatusStr   = $"Статус: {translateStatus(a.Status)}"
                })
                .ToList();

            appointmentsList.ItemsSource = list;
        }

        private void loadLevels()
        {
            using var db = new AppDbContext();
            var user = db.Users.Include(u => u.QualificationLevel).First(u => u.UserId == currentUser.UserId);
            currentLevelText.Text = $"Текущий уровень: {user.QualificationLevel?.LevelName ?? "не присвоен"}";

            var levels = db.QualificationLevels.OrderBy(l => l.LevelRank).ToList();
            levelCombo.Items.Clear();
            foreach (var l in levels)
                levelCombo.Items.Add(new ComboBoxItem { Content = l.LevelName, Tag = l.LevelId });
        }

        private async void onSubmitRequestClick(object? sender, RoutedEventArgs e)
        {
            reqError.IsVisible   = false;
            reqSuccess.IsVisible = false;

            if (levelCombo.SelectedItem is not ComboBoxItem item)
            {
                reqError.Text = "Выберите желаемый уровень."; reqError.IsVisible = true; return;
            }

            var targetLevelId = (long)item.Tag!;
            var comment = commentBox.Text?.Trim();

            using var db = new AppDbContext();

            // Проверка — нет ли уже активной заявки
            var hasPending = await db.QualificationRequests.AnyAsync(r =>
                r.MasterUserId == currentUser.UserId && r.Status == "pending");

            if (hasPending)
            {
                reqError.Text = "У вас уже есть заявка на рассмотрении.";
                reqError.IsVisible = true;
                return;
            }

            db.QualificationRequests.Add(new QualificationRequest
            {
                MasterUserId  = currentUser.UserId,
                TargetLevelId = targetLevelId,
                Comment       = comment,
                Status        = "pending"
            });

            await db.SaveChangesAsync();
            commentBox.Text      = "";
            reqSuccess.Text      = "Заявка отправлена!";
            reqSuccess.IsVisible = true;
        }

        private static string translateStatus(string s) => s switch
        {
            "booked"    => "Ожидает",
            "confirmed" => "Подтверждено",
            "completed" => "Завершено",
            "cancelled" => "Отменено",
            _           => s
        };
    }
}
