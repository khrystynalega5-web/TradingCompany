
using Microsoft.Win32;

namespace TradingCompany.Wpf.Services
{
    public class PhotoPickerService : IPhotoPickerService
    {
        public string? SelectPhoto()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Оберіть фотографію профілю",
                Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Multiselect = false,
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == true)
            {
                return dialog.FileName;
            }

            return null;
        }
    }
}
