
using System;
using System.Windows;
using TradingCompany.Wpf.Views;

namespace TradingCompany.Wpf.Services
{
    public class UserRegistrationWindowService : IUserRegistrationWindowService
    {
        private readonly Func<RegisterWindow> _windowFactory;

        public UserRegistrationWindowService(
            Func<RegisterWindow> windowFactory)
        {
            _windowFactory = windowFactory;
        }

        public void ShowRegistrationWindow()
        {
            var window = _windowFactory();

            if (Application.Current.MainWindow is LoginWindow loginWindow &&
                loginWindow.IsVisible)
            {
                window.Owner = loginWindow;
            }

            window.ShowDialog();
        }
    }
}
