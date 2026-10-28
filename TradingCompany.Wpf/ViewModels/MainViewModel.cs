
using System;
using System.Windows.Input;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Wpf.Commands;
using TradingCompany.Wpf.Services;

namespace TradingCompany.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IWindowNavigationService _navigationService;
        private readonly Func<UserDto, ProfileViewModel> _profileViewModelFactory;
        private readonly IUserService _userService;

        private readonly HomeViewModel _homeViewModel;
        private ProfileViewModel? _profileViewModel;
        private ViewModelBase _currentViewModel;

        public MainViewModel(
            UserDto currentUser,
            IWindowNavigationService navigationService,
            Func<UserDto, ProfileViewModel> profileViewModelFactory,
            IUserService userService)
        {
            CurrentUser = currentUser;

            _navigationService = navigationService;
            _profileViewModelFactory = profileViewModelFactory;
            _userService = userService;

            _homeViewModel = new HomeViewModel();
            _currentViewModel = _homeViewModel;

            OpenHomeCommand = new RelayCommand(
                _ => OpenHome());

            OpenProfileCommand = new RelayCommand(
                _ => OpenProfile(),
                _ => CanOpenProfile());

            LogoutCommand = new RelayCommand(
                _ => Logout());
        }

        public UserDto CurrentUser { get; }

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set => SetField(ref _currentViewModel, value);
        }

        public ICommand OpenHomeCommand { get; }

        public ICommand OpenProfileCommand { get; }

        public ICommand LogoutCommand { get; }

        private void OpenHome()
        {
            CurrentViewModel = _homeViewModel;
        }

        private bool CanOpenProfile()
        {
            return CurrentUser.Role == "User";
        }

        private void OpenProfile()
        {
            if (!CanOpenProfile())
            {
                return;
            }

            _profileViewModel ??=
                _profileViewModelFactory(CurrentUser);

            CurrentViewModel = _profileViewModel;
        }

        private void Logout()
        {
            _userService.Logout();

            _navigationService.ShowLoginWindow();
        }
    }
}
