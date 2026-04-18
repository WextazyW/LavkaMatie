using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace LavkaMatie.Views
{
    public partial class ConfirmDialog : Window
    {
        public ConfirmDialog()
        {
            InitializeComponent();
        }

        public ConfirmDialog(string message)
        {
            InitializeComponent();
            messageText.Text = message;
        }

        private void onTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            BeginMoveDrag(e);
        }

        private void onYesClick(object? sender, RoutedEventArgs e) => Close(true);
        private void onNoClick(object? sender, RoutedEventArgs e) => Close(false);
    }
}
