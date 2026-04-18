using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class ModeratorQualificationControl : UserControl
    {
        private User currentUser;

        public ModeratorQualificationControl() { InitializeComponent(); currentUser = null!; }

        public ModeratorQualificationControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadRequests();
        }

        public void loadRequests()
        {
            using var db = new AppDbContext();
            var list = db.QualificationRequests
                .Include(r => r.MasterUser)
                .Include(r => r.TargetLevel)
                .OrderBy(r => r.Status == "pending" ? 0 : 1)
                .ThenByDescending(r => r.CreatedAt)
                .ToList()
                .Select(r => new
                {
                    RequestId   = r.RequestId,
                    MasterName  = $"{r.MasterUser.LastName} {r.MasterUser.FirstName}",
                    TargetLevel = $"Запрашиваемый уровень: {r.TargetLevel.LevelName}",
                    Comment     = r.Comment ?? "",
                    StatusStr   = $"Статус: {translateStatus(r.Status)}",
                    DateStr     = r.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                })
                .ToList();

            requestsList.ItemsSource = list;
        }

        private async void onApproveClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is long requestId)
                await resolveRequest(requestId, "approved");
        }

        private async void onRejectClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is long requestId)
                await resolveRequest(requestId, "rejected");
        }

        private async System.Threading.Tasks.Task resolveRequest(long requestId, string status)
        {
            using var db = new AppDbContext();
            var req = await db.QualificationRequests
                .Include(r => r.MasterUser)
                .FirstAsync(r => r.RequestId == requestId);

            req.Status     = status;
            req.ReviewedBy = currentUser.UserId;
            req.ReviewedAt = DateTime.UtcNow;

            if (status == "approved")
            {
                req.MasterUser.QualificationLevelId = req.TargetLevelId;
            }

            await db.SaveChangesAsync();
            loadRequests();
        }

        private static string translateStatus(string s) => s switch
        {
            "pending"  => "На рассмотрении",
            "approved" => "Одобрено",
            "rejected" => "Отклонено",
            _          => s
        };
    }
}
