
using System;
using System.Threading.Tasks;
using System.Windows.Input;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Wpf.Commands;
using TradingCompany.Wpf.Services;

namespace TradingCompany.Wpf.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IUserService _userService;
        private readonly IUserRegistrationWindowService _registrationWindowService;
        private readonly IWindowNavigationService _navigationService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isBusy;

        public LoginViewModel(
            IUserService userService,
            IUserRegistrationWindowService registrationWindowService,
            IWindowNavigationService navigationService)
        {
            _userService = userService;
            _registrationWindowService = registrationWindowService;
            _navigationService = navigationService;

            LoginCommand = new RelayCommand(
                async _ => await ExecuteLogin(),
                _ => !IsBusy);

            OpenRegisterCommand = new RelayCommand(
                _ => ExecuteOpenRegister(),
                _ => !IsBusy);
        }

        public string Username
        {
            get => _username;
            set => SetField(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetField(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetField(ref _errorMessage, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetField(ref _isBusy, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public ICommand LoginCommand { get; }

        public ICommand OpenRegisterCommand { get; }

        private void ExecuteOpenRegister()
        {
            _registrationWindowService.ShowRegistrationWindow();
        }

        private async Task ExecuteLogin()
        {
            if (IsBusy)
            {
                return;
            }

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Будь ласка, заповніть усі поля!";
                return;
            }

            IsBusy = true;

            try
            {
                UserDto? user = await _userService.AuthenticateAsync(
                    Username.Trim(),
                    Password);

                if (user == null)
                {
                    ErrorMessage = "Невірний логін або пароль!";
                    return;
                }

                if (user.Role != "User")
                {
                    _userService.Logout();
                    ErrorMessage = "У вас немає доступу до цього функціоналу.";
                    return;
                }

                _navigationService.ShowMainWindow(user);

                Password = string.Empty;
            }
            catch (Exception)
            {
                ErrorMessage = "Не вдалося виконати вхід. Перевірте підключення до бази даних.";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
