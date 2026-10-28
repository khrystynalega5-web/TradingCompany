
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Wpf.Commands;
using TradingCompany.Wpf.Services;

namespace TradingCompany.Wpf.ViewModels
{
    public class ProfileViewModel : ViewModelBase, INotifyDataErrorInfo
    {
        private readonly IUserService _userService;
        private readonly IPhotoPickerService _photoPickerService;
        private readonly UserDto _currentUser;

        private readonly Dictionary<string, List<string>> _errors = new();

        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _address = string.Empty;
        private string _gender = string.Empty;
        private string _bankCardLastFour = string.Empty;
        private string _currentPassword = string.Empty;
        private string _newPassword = string.Empty;
        private string _newRecoveryKeyword = string.Empty;
        private string _statusMessage = string.Empty;
        private string? _selectedPhotoPath;
        private string? _photoPath;

        private BitmapImage? _profileImage;
        private Brush _statusBrush = Brushes.ForestGreen;
        private bool _isBusy;


        public ProfileViewModel(
            UserDto user,
            IUserService userService,
            IPhotoPickerService photoPickerService)

        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _userService = userService;

            _firstName = user.FirstName;
            _lastName = user.LastName;
            _email = user.Email;
            _phoneNumber = user.Phone ?? string.Empty;
            _address = user.Address ?? string.Empty;
            _gender = user.Gender ?? string.Empty;
            _bankCardLastFour = user.BankCardLastFour ?? string.Empty;
            _photoPath = user.PhotoPath;
            _photoPickerService = photoPickerService;

            SaveCommand = new RelayCommand(
                async _ => await ExecuteSaveAsync(),
                _ => !IsBusy && !HasErrors);

            UploadPhotoCommand = new RelayCommand(
                _ => ExecuteUploadPhoto(),
                _ => !IsBusy);

            LoadProfileImage(_photoPath);
            ValidateAll();
        }

        public List<string> Genders { get; } = new()
        {
            "Жіноча",
            "Чоловіча"
        };

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (SetField(ref _firstName, value))
                    ValidateFirstName();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (SetField(ref _lastName, value))
                    ValidateLastName();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (SetField(ref _email, value))
                    ValidateEmail();
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (SetField(ref _phoneNumber, value))
                    ValidatePhoneNumber();
            }
        }

        public string Address
        {
            get => _address;
            set => SetField(ref _address, value);
        }

        public string Gender
        {
            get => _gender;
            set => SetField(ref _gender, value);
        }

        public string BankCardLastFour
        {
            get => _bankCardLastFour;
            set
            {
                if (SetField(ref _bankCardLastFour, value))
                    ValidateBankCard();
            }
        }

        public string CurrentPassword
        {
            get => _currentPassword;
            set
            {
                if (SetField(ref _currentPassword, value))
                    ValidateCurrentPassword();
            }
        }

        public string NewPassword
        {
            get => _newPassword;
            set
            {
                if (SetField(ref _newPassword, value))
                {
                    ValidateNewPassword();
                    ValidateCurrentPassword();
                }
            }
        }

        public string NewRecoveryKeyword
        {
            get => _newRecoveryKeyword;
            set
            {
                if (SetField(ref _newRecoveryKeyword, value))
                {
                    ValidateRecoveryKeyword();
                    ValidateCurrentPassword();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        public Brush StatusBrush
        {
            get => _statusBrush;
            set => SetField(ref _statusBrush, value);
        }

        public BitmapImage? ProfileImage
        {
            get => _profileImage;
            set => SetField(ref _profileImage, value);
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

        public ICommand SaveCommand { get; }

        public ICommand UploadPhotoCommand { get; }

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public event Action? SensitiveFieldsResetRequested;

        public bool HasErrors => _errors.Values.Any(x => x.Count > 0);

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.Values.SelectMany(x => x).ToList();

            if (_errors.TryGetValue(propertyName, out var errors))
                return errors;

            return Enumerable.Empty<string>();
        }

        private void SetError(string propertyName, string? message)
        {
            _errors.Remove(propertyName);

            if (!string.IsNullOrEmpty(message))
                _errors[propertyName] = new List<string> { message };

            ErrorsChanged?.Invoke(
                this,
                new DataErrorsChangedEventArgs(propertyName));

            OnPropertyChanged(nameof(HasErrors));
            CommandManager.InvalidateRequerySuggested();
        }

        private void ValidateFirstName()
        {
            string name = FirstName.Trim();

            SetError(
                nameof(FirstName),
                name.Length < 2 || name.Length > 100
                    ? "Ім'я повинно містити від 2 до 100 символів."
                    : null);
        }

        private void ValidateLastName()
        {
            string name = LastName.Trim();

            SetError(
                nameof(LastName),
                name.Length < 2 || name.Length > 100
                    ? "Прізвище повинно містити від 2 до 100 символів."
                    : null);
        }

        private void ValidateEmail()
        {
            string email = Email.Trim();

            bool valid = MailAddress.TryCreate(email, out var address)
                         && address.Address == email
                         && address.Host.Contains('.')
                         && email.Length <= 254;

            SetError(
                nameof(Email),
                valid ? null : "Введіть коректну електронну адресу.");
        }

        private void ValidatePhoneNumber()
        {
            string phone = PhoneNumber.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                SetError(nameof(PhoneNumber), null);
                return;
            }

            string digits = phone.StartsWith("+")
                ? phone.Substring(1)
                : phone;

            bool valid = digits.Length >= 7
                         && digits.Length <= 15
                         && digits.All(c => c >= '0' && c <= '9');

            SetError(
                nameof(PhoneNumber),
                valid ? null : "Введіть коректний номер телефону.");
        }

        private void ValidateBankCard()
        {
            string card = BankCardLastFour.Trim();

            bool valid = string.IsNullOrEmpty(card)
                         || (card.Length == 4 &&
                             card.All(c => c >= '0' && c <= '9'));

            SetError(
                nameof(BankCardLastFour),
                valid ? null : "Введіть лише останні 4 цифри картки.");
        }

        private void ValidateNewPassword()
        {
            bool valid = string.IsNullOrEmpty(NewPassword)
                         || (NewPassword.Length >= 8 &&
                             NewPassword.Length <= 128 &&
                             !string.IsNullOrWhiteSpace(NewPassword));

            SetError(
                nameof(NewPassword),
                valid ? null : "Новий пароль повинен містити від 8 до 128 символів.");
        }

        private void ValidateRecoveryKeyword()
        {
            bool valid = string.IsNullOrEmpty(NewRecoveryKeyword)
                         || (NewRecoveryKeyword.Length >= 3 &&
                             NewRecoveryKeyword.Length <= 100 &&
                             !string.IsNullOrWhiteSpace(NewRecoveryKeyword));

            SetError(
                nameof(NewRecoveryKeyword),
                valid ? null : "Ключове слово повинно містити від 3 до 100 символів.");
        }

        private void ValidateCurrentPassword()
        {
            bool changingSensitiveData =
                !string.IsNullOrEmpty(NewPassword)
                || !string.IsNullOrEmpty(NewRecoveryKeyword);

            bool valid = !changingSensitiveData
                         || !string.IsNullOrWhiteSpace(CurrentPassword);

            SetError(
                nameof(CurrentPassword),
                valid ? null : "Введіть поточний пароль для підтвердження змін.");
        }

        private void ValidateAll()
        {
            ValidateFirstName();
            ValidateLastName();
            ValidateEmail();
            ValidatePhoneNumber();
            ValidateBankCard();
            ValidateNewPassword();
            ValidateRecoveryKeyword();
            ValidateCurrentPassword();
        }

        private static BitmapImage CreateImage(string path)
        {
            var image = new BitmapImage();

            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(Path.GetFullPath(path));
            image.EndInit();
            image.Freeze();

            return image;
        }

        private void LoadProfileImage(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                ProfileImage = null;
                return;
            }

            try
            {
                ProfileImage = CreateImage(path);
            }
            catch
            {
                ProfileImage = null;
            }
        }


        private void ExecuteUploadPhoto()
        {
            string? selectedPath = _photoPickerService.SelectPhoto();

            if (string.IsNullOrWhiteSpace(selectedPath))
            {
                return;
            }

            try
            {
                var file = new FileInfo(selectedPath);

                if (file.Length > 5 * 1024 * 1024)
                {
                    SetStatus("Розмір фотографії не повинен перевищувати 5 МБ.", true);
                    return;
                }

                var image = CreateImage(selectedPath);

                ProfileImage = image;
                _selectedPhotoPath = selectedPath;

                SetStatus("Фотографію вибрано. Збережіть зміни.", false);
            }
            catch
            {
                SetStatus("Не вдалося відкрити вибране зображення.", true);
            }
        }

        private async Task ExecuteSaveAsync()
        {
            if (IsBusy)
                return;

            ValidateAll();

            if (HasErrors)
            {
                SetStatus("Виправте помилки у полях профілю.", true);
                return;
            }

            IsBusy = true;

            string? copiedPhotoPath = null;

            try
            {
                SetStatus("Збереження...", false);

                string? newPhotoPath = _photoPath;

                if (!string.IsNullOrEmpty(_selectedPhotoPath))
                {
                    string folder = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "TradingCompany",
                        "Images");

                    Directory.CreateDirectory(folder);

                    string extension = Path.GetExtension(_selectedPhotoPath)
                        .ToLowerInvariant();

                    newPhotoPath = Path.Combine(
                        folder,
                        $"{Guid.NewGuid():N}{extension}");

                    File.Copy(_selectedPhotoPath, newPhotoPath);

                    copiedPhotoPath = newPhotoPath;
                }

                var profile = new UpdateProfileDto
                {
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Email = Email.Trim(),
                    Phone = PhoneNumber.Trim(),
                    Address = Address.Trim(),
                    Gender = Gender,
                    BankCardLastFour = BankCardLastFour.Trim(),
                    PhotoPath = newPhotoPath,
                    CurrentPassword = CurrentPassword,
                    NewPassword = NewPassword,
                    NewRecoveryKeyword = NewRecoveryKeyword
                };

                UserDto updatedUser =
                    await _userService.UpdateProfileAsync(profile);

                _currentUser.FirstName = updatedUser.FirstName;
                _currentUser.LastName = updatedUser.LastName;
                _currentUser.Email = updatedUser.Email;
                _currentUser.Phone = updatedUser.Phone;
                _currentUser.Address = updatedUser.Address;
                _currentUser.Gender = updatedUser.Gender;
                _currentUser.BankCardLastFour = updatedUser.BankCardLastFour;
                _currentUser.PhotoPath = updatedUser.PhotoPath;

                _photoPath = updatedUser.PhotoPath;
                _selectedPhotoPath = null;

                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                NewRecoveryKeyword = string.Empty;

                SensitiveFieldsResetRequested?.Invoke();

                SetStatus("Зміни успішно збережено!", false);
            }
            catch (ArgumentException ex)
            {
                DeleteCopiedPhoto(copiedPhotoPath);
                SetStatus(ex.Message, true);
            }
            catch (UnauthorizedAccessException)
            {
                DeleteCopiedPhoto(copiedPhotoPath);
                SetStatus("Неправильний пароль або недостатньо прав.", true);
            }
            catch (Exception)
            {
                DeleteCopiedPhoto(copiedPhotoPath);
                SetStatus("Не вдалося зберегти зміни профілю.", true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private static void DeleteCopiedPhoto(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }

        private void SetStatus(string message, bool isError)
        {
            StatusBrush = isError
                ? Brushes.IndianRed
                : Brushes.ForestGreen;

            StatusMessage = message;
        }
    }
}
