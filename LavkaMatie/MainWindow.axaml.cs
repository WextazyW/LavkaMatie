using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using LavkaMatie.Data;
using LavkaMatie.Views;
using LavkaMatie.Views.Controls;
using System.IO;
using System.Linq;

namespace LavkaMatie
{
    public partial class MainWindow : Window
    {
        private User currentUser = null!;
        private ServicesListControl? servicesControl;
        private bool isServicesView = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            loadLogo();
            setupNav();
        }

        private void loadLogo()
        {
            var basePath = System.AppDomain.CurrentDomain.BaseDirectory;
            var path = System.IO.Path.Combine(basePath, "Photos", "Logo", "Logo.png");
            if (System.IO.File.Exists(path))
                logoImage.Source = new Bitmap(path);
        }

        private void setupNav()
        {
            userInfoText.Text = $"{currentUser.LastName} {currentUser.FirstName}  |  {currentUser.Role.RoleName}";

            navPanel.Children.Clear();
            var role = currentUser.Role.RoleName;

            addNavBtn("Услуги", () => showServicesView());

            if (role == "Клиент")
            {
                addNavBtn("Профиль / Баланс", () => hideTabsAndShow(new ProfileControl(currentUser)));
                addNavBtn("Запись на услугу",  () => hideTabsAndShow(new BookingControl(currentUser)));
                addNavBtn("Мои отзывы",        () => hideTabsAndShow(new ReviewControl(currentUser)));
            }

            if (role == "Мастер")
            {
                addNavBtn("Мои клиенты", () => hideTabsAndShow(new MasterControl(currentUser)));
            }

            if (role == "Модератор")
            {
                addNavBtn("Управление услугами", () => hideTabsAndShow(new ModeratorServicesControl(currentUser)));
                addNavBtn("Заявки квалификации", () => hideTabsAndShow(new ModeratorQualificationControl(currentUser)));
            }

            if (role == "Администратор")
            {
                addNavBtn("Пользователи", () => hideTabsAndShow(new AdminUsersControl(currentUser)));
            }

            showServicesView();
        }

        private void addNavBtn(string label, System.Action action)
        {
            var btn = new Button { Content = label, Classes = { "navBtn" } };
            btn.Click += (_, _) => action();
            navPanel.Children.Add(btn);
        }

        private void showServicesView()
        {
            isServicesView = true;
            directionTabs.IsVisible = true;
            loadDirectionTabs();
        }

        private void hideTabsAndShow(object control)
        {
            isServicesView = false;
            directionTabs.IsVisible = false;
            mainContent.Content = control;
        }

        private void loadDirectionTabs()
        {
            using var db = new Data.AppDbContext();
            var directions = db.Directions.OrderBy(d => d.DirectionName).ToList();

            directionTabs.Items.Clear();
            directionTabs.Items.Add(new TabItem { Header = "Все", Tag = (long?)null });
            foreach (var d in directions)
                directionTabs.Items.Add(new TabItem { Header = d.DirectionName, Tag = d.DirectionId });

            directionTabs.SelectedIndex = 0;
        }

        private void onDirectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!isServicesView) return;
            if (directionTabs.SelectedItem is not TabItem tab) return;

            var dirId = tab.Tag as long?;
            servicesControl = new ServicesListControl(currentUser);
            servicesControl.loadServices(dirId);
            mainContent.Content = servicesControl;
        }

        private async void onLogoutClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new ConfirmDialog("Выйти из аккаунта?");
            if (!await dialog.ShowDialog<bool>(this)) return;
            Close();
        }

        private async void onCloseClick(object? sender, RoutedEventArgs e)
        {
            var dialog = new ConfirmDialog("Закрыть приложение?");
            if (await dialog.ShowDialog<bool>(this)) Close();
        }

        private void onMinimizeClick(object? sender, RoutedEventArgs e) =>
            WindowState = WindowState.Minimized;

        private void onTitleBarPointerPressed(object? sender, PointerPressedEventArgs e) =>
            BeginMoveDrag(e);
    }
}
