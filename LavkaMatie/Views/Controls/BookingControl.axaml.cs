using Avalonia.Controls;
using Avalonia.Interactivity;
using LavkaMatie.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LavkaMatie.Views.Controls
{
    public partial class BookingControl : UserControl
    {
        private User currentUser;
        private List<MasterService> masterServices = new();

        public BookingControl() { InitializeComponent(); currentUser = null!; }

        public BookingControl(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadServices();
            loadMyAppointments();
        }

        private void loadServices()
        {
            using var db = new AppDbContext();
            var services = db.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToList();

            serviceCombo.Items.Clear();
            foreach (var s in services)
                serviceCombo.Items.Add(new ComboBoxItem { Content = s.ServiceName, Tag = s.ServiceId });
        }

        private void onServiceSelected(object? sender, SelectionChangedEventArgs e)
        {
            masterCombo.Items.Clear();
            masterCombo.IsEnabled = false;
            priceInfo.Text = "";

            if (serviceCombo.SelectedItem is not ComboBoxItem item) return;
            var serviceId = (long)item.Tag!;

            using var db = new AppDbContext();
            var service = db.Services.Find(serviceId);
            if (service != null)
                priceInfo.Text = $"Стоимость: {service.Price:N0} ₽  |  Длительность: {service.DurationMin} мин.";

            masterServices = db.MasterServices
                .Include(ms => ms.MasterUser)
                .Where(ms => ms.ServiceId == serviceId && ms.IsActive)
                .ToList();

            foreach (var ms in masterServices)
            {
                var name = $"{ms.MasterUser.LastName} {ms.MasterUser.FirstName}";
                masterCombo.Items.Add(new ComboBoxItem { Content = name, Tag = ms.MasterServiceId });
            }

            masterCombo.IsEnabled = masterServices.Count > 0;
        }

        private async void onBookClick(object? sender, RoutedEventArgs e)
        {
            bookError.IsVisible   = false;
            bookSuccess.IsVisible = false;

            if (masterCombo.SelectedItem is not ComboBoxItem masterItem)
            {
                bookError.Text = "Выберите мастера."; bookError.IsVisible = true; return;
            }
            if (datePicker.SelectedDate == null)
            {
                bookError.Text = "Выберите дату."; bookError.IsVisible = true; return;
            }

            var masterServiceId = (long)masterItem.Tag!;
            var date = datePicker.SelectedDate.Value.Date;
            var time = timePicker.SelectedTime ?? TimeSpan.FromHours(9);

            // DateTime.SpecifyKind обязателен — PostgreSQL timestamptz принимает только UTC
            var appointmentAt = DateTime.SpecifyKind(date + time, DateTimeKind.Utc);

            using var db = new AppDbContext();

            // Проверка баланса
            var serviceId = ((long)((ComboBoxItem)serviceCombo.SelectedItem!).Tag!);
            var service = await db.Services.FindAsync(serviceId);
            var client = await db.Users.FindAsync(currentUser.UserId);

            if (service != null && client != null && client.Balance < service.Price)
            {
                bookError.Text = $"Недостаточно средств. Стоимость услуги: {service.Price:N0} ₽, ваш баланс: {client.Balance:N0} ₽.";
                bookError.IsVisible = true;
                return;
            }

            var conflict = await db.Appointments.AnyAsync(a =>
                a.MasterServiceId == masterServiceId &&
                a.AppointmentAt == appointmentAt);

            if (conflict)
            {
                bookError.Text = "Это время уже занято. Выберите другое.";
                bookError.IsVisible = true;
                return;
            }

            // Номер в очереди на эту дату
            var queueNumber = await db.Appointments
                .Where(a => a.MasterServiceId == masterServiceId && a.QueueDate == DateOnly.FromDateTime(date))
                .CountAsync() + 1;

            var appointment = new Appointment
            {
                ClientUserId    = currentUser.UserId,
                MasterServiceId = masterServiceId,
                AppointmentAt   = appointmentAt,
                QueueDate       = DateOnly.FromDateTime(date),
                QueueNumber     = queueNumber,
                Status          = "booked"
            };

            db.Appointments.Add(appointment);

            // Списание средств с баланса клиента
            if (service != null && client != null)
                client.Balance -= service.Price;

            await db.SaveChangesAsync();

            bookSuccess.Text = $"Вы записаны! Ваш номер в очереди: {queueNumber}";
            bookSuccess.IsVisible = true;
            loadMyAppointments();
        }

        private void loadMyAppointments()
        {
            using var db = new AppDbContext();
            var list = db.Appointments
                .Include(a => a.MasterService).ThenInclude(ms => ms.Service)
                .Include(a => a.MasterService).ThenInclude(ms => ms.MasterUser)
                .Where(a => a.ClientUserId == currentUser.UserId)
                .OrderByDescending(a => a.AppointmentAt)
                .ToList()
                .Select(a => new
                {
                    ServiceName = a.MasterService.Service.ServiceName,
                    MasterName  = $"{a.MasterService.MasterUser.LastName} {a.MasterService.MasterUser.FirstName}",
                    DateStr     = $"Дата: {a.AppointmentAt:dd.MM.yyyy HH:mm}",
                    QueueStr    = $"Номер в очереди: {a.QueueNumber}",
                    Status      = $"Статус: {a.Status}"
                })
                .ToList();

            myAppointmentsList.ItemsSource = list;
        }
    }
}
