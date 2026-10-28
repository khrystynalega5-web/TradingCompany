
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Wpf.Commands;

namespace TradingCompany.Wpf.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly IUserService _userService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _recoveryKeyword = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isBusy;

        public RegisterViewModel(IUserService userService)
        {
            _userService = userService;

            RegisterCommand = new RelayCommand(
                async parameter => await ExecuteRegisterAsync(parameter),
                CanExecuteRegister);
        }

        public string Username
        {
            get => _username;
            set
            {
                if (SetField(ref _username, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (SetField(ref _password, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (SetField(ref _firstName, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (SetField(ref _lastName, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (SetField(ref _email, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Phone
        {
            get => _phone;
            set => SetField(ref _phone, value);
        }

        public string Address
        {
            get => _address;
            set => SetField(ref _address, value);
        }

        public string RecoveryKeyword
        {
            get => _recoveryKeyword;
            set
            {
                if (SetField(ref _recoveryKeyword, value))
                    CommandManager.InvalidateRequerySuggested();
            }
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
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand RegisterCommand { get; }

        private bool CanExecuteRegister(object? parameter)
        {
            return !IsBusy &&
                   !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(RecoveryKeyword);
        }

        private async Task ExecuteRegisterAsync(object? parameter)
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;
            IsBusy = true;

            try
            {
                var newUser = new RegisterUserDto
                {
                    Username = Username.Trim(),
                    Password = Password,
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Email = Email.Trim(),
                    Phone = Phone.Trim(),
                    Address = Address.Trim(),
                    RecoveryKeyword = RecoveryKeyword
                };

                bool success = await _userService.RegisterAsync(newUser);

                if (!success)
                {
                    ErrorMessage = "Користувач із таким логіном уже існує!";
                    return;
                }

                MessageBox.Show(
                    "Реєстрація успішна! Тепер ви можете увійти в систему.",
                    "Успіх",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Password = string.Empty;
                RecoveryKeyword = string.Empty;

                if (parameter is Window registerWindow)
                {
                    registerWindow.Close();
                }
            }
            catch (ArgumentException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                ErrorMessage = "Не вдалося зареєструвати користувача. Перевірте підключення до бази даних.";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
