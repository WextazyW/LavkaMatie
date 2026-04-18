using Avalonia.Controls;
using Avalonia.Media.Imaging;
using LavkaMatie.Data;
using System.IO;

namespace LavkaMatie.Views.Controls
{
    public partial class ServiceCardControl : UserControl
    {
        public ServiceCardControl()
        {
            InitializeComponent();
        }

        public void setService(Service service, string masterName)
        {
            nameText.Text      = service.ServiceName;
            directionText.Text = service.Direction?.DirectionName ?? "";
            masterText.Text    = string.IsNullOrEmpty(masterName)
                ? "Мастер не назначен"
                : $"Мастер: {masterName}";
            priceText.Text    = $"{service.Price:N0} ₽";
            durationText.Text = $"{service.DurationMin} мин.";
            updatedText.Text  = $"Обновлено: {service.UpdatedAt:dd.MM.yyyy HH:mm}";

            if (!string.IsNullOrEmpty(service.PhotoPath))
            {
                // Путь относительно папки с exe
                var basePath = System.AppDomain.CurrentDomain.BaseDirectory;
                var fullPath = Path.Combine(basePath, service.PhotoPath);

                if (File.Exists(fullPath))
                {
                    try
                    {
                        serviceImage.Source    = new Bitmap(fullPath);
                        serviceImage.IsVisible = true;
                    }
                    catch { /* фото не загрузилось */ }
                }
            }
        }
    }
}
