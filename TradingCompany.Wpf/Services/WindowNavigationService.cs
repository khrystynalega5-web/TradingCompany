
using System;
using System.Windows;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Wpf.ViewModels;
using TradingCompany.Wpf.Views;

namespace TradingCompany.Wpf.Services
{
    public class WindowNavigationService : IWindowNavigationService
    {
        private readonly Func<LoginWindow> _loginWindowFactory;
        private readonly Func<MainWindow> _mainWindowFactory;
        private readonly Func<UserDto, ProfileViewModel> _profileViewModelFactory;
        private readonly IUserService _userService;

        public WindowNavigationService(
            Func<LoginWindow> loginWindowFactory,
            Func<MainWindow> mainWindowFactory,
            Func<UserDto, ProfileViewModel> profileViewModelFactory,
            IUserService userService)
        {
            _loginWindowFactory = loginWindowFactory;
            _mainWindowFactory = mainWindowFactory;
            _profileViewModelFactory = profileViewModelFactory;
            _userService = userService;
        }

        public void ShowMainWindow(UserDto user)
        {
            Window? previousWindow = Application.Current.MainWindow;

            MainWindow mainWindow = _mainWindowFactory();

            mainWindow.DataContext = new MainViewModel(
                user,
                this,
                _profileViewModelFactory,
                _userService);

            Application.Current.MainWindow = mainWindow;

            mainWindow.Show();

            if (previousWindow != null &&
                previousWindow != mainWindow)
            {
                previousWindow.Close();
            }
        }

        public void ShowLoginWindow()
        {
            Window? previousWindow = Application.Current.MainWindow;

            LoginWindow loginWindow = _loginWindowFactory();

            Application.Current.MainWindow = loginWindow;

            loginWindow.Show();

            if (previousWindow != null &&
                previousWindow != loginWindow)
            {
                previousWindow.Close();
            }
        }
    }
}
