
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using TradingCompany.Bll.Security;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories.Interface;
using TradingCompany.Dto;

namespace TradingCompany.Bll.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserSession _session;

        public UserService(
            IUserRepository userRepository,
            ICurrentUserSession session)
        {
            _userRepository = userRepository;
            _session = session;
        }

        public async Task<UserDto?> AuthenticateAsync(
            string username,
            string password)
        {
            _session.SignOut();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = await _userRepository.GetByUsernameAsync(
                username.Trim());

            if (user == null ||
                !PasswordSecurity.Verify(password, user.PasswordHash))
            {
                return null;
            }

            _session.SignIn(user.Id, user.Role);

            return MapToDto(user);
        }

        public async Task<bool> RegisterAsync(RegisterUserDto newUser)
        {
            ValidateRegistration(newUser);

            string username = newUser.Username.Trim();

            var existingUser = await _userRepository
                .GetByUsernameAsync(username);

            if (existingUser != null)
            {
                return false;
            }

            var userEntity = new User
            {
                Username = username,
                PasswordHash = PasswordSecurity.Hash(newUser.Password),
                FirstName = newUser.FirstName.Trim(),
                LastName = newUser.LastName.Trim(),
                Email = newUser.Email.Trim(),
                Phone = newUser.Phone?.Trim(),
                Address = newUser.Address?.Trim(),
                RecoveryKeyword = PasswordSecurity.Hash(
                    newUser.RecoveryKeyword),
                Role = "User"
            };

            await _userRepository.AddAsync(userEntity);

            return true;
        }

        public async Task<UserDto?> GetCurrentUserAsync()
        {
            if (!_session.IsAuthenticated)
            {
                return null;
            }

            var user = await _userRepository.GetByIdAsync(
                _session.UserId!.Value);

            if (user == null)
            {
                return null;
            }

            return MapToDto(user);
        }

        public async Task<UserDto> UpdateProfileAsync(
            UpdateProfileDto profile)
        {
            if (!_session.IsAuthenticated ||
                _session.Role != "User")
            {
                throw new UnauthorizedAccessException(
                    "Недостатньо прав для редагування профілю.");
            }

            ValidateProfile(profile);

            var user = await _userRepository.GetByIdAsync(
                _session.UserId!.Value);

            if (user == null)
            {
                throw new KeyNotFoundException(
                    "Користувача не знайдено.");
            }

            if (user.Role != "User")
            {
                throw new UnauthorizedAccessException(
                    "Редагування профілю заборонено.");
            }

            bool changePassword =
                !string.IsNullOrEmpty(profile.NewPassword);

            bool changeKeyword =
                !string.IsNullOrEmpty(profile.NewRecoveryKeyword);

            if (changePassword || changeKeyword)
            {
                if (!PasswordSecurity.Verify(
                    profile.CurrentPassword ?? string.Empty,
                    user.PasswordHash))
                {
                    throw new UnauthorizedAccessException(
                        "Неправильний поточний пароль.");
                }
            }

            user.FirstName = profile.FirstName.Trim();
            user.LastName = profile.LastName.Trim();
            user.Email = profile.Email.Trim();
            user.Phone = profile.Phone?.Trim();
            user.Address = profile.Address?.Trim();
            user.Gender = profile.Gender;
            user.BankCardDetails = profile.BankCardLastFour?.Trim();
            user.PhotoPath = profile.PhotoPath;

            if (changePassword)
            {
                user.PasswordHash = PasswordSecurity.Hash(
                    profile.NewPassword!);
            }

            if (changeKeyword)
            {
                user.RecoveryKeyword = PasswordSecurity.Hash(
                    profile.NewRecoveryKeyword!);
            }

            await _userRepository.UpdateAsync(user);

            return MapToDto(user);
        }

        public void Logout()
        {
            _session.SignOut();
        }

        private static void ValidateRegistration(
            RegisterUserDto user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            if (string.IsNullOrWhiteSpace(user.Username) ||
                user.Username.Trim().Length < 3 ||
                user.Username.Trim().Length > 50)
            {
                throw new ArgumentException(
                    "Логін повинен містити від 3 до 50 символів.");
            }

            ValidatePassword(user.Password);
            ValidateName(user.FirstName, "Ім'я");
            ValidateName(user.LastName, "Прізвище");
            ValidateEmail(user.Email);
            ValidatePhone(user.Phone);

            if (string.IsNullOrWhiteSpace(user.RecoveryKeyword) ||
                user.RecoveryKeyword.Length < 3 ||
                user.RecoveryKeyword.Length > 100)
            {
                throw new ArgumentException(
                    "Ключове слово повинно містити від 3 до 100 символів.");
            }
        }

        private static void ValidateProfile(UpdateProfileDto profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            ValidateName(profile.FirstName, "Ім'я");
            ValidateName(profile.LastName, "Прізвище");
            ValidateEmail(profile.Email);
            ValidatePhone(profile.Phone);

            if (!string.IsNullOrEmpty(profile.Gender) &&
                profile.Gender != "Жіноча" &&
                profile.Gender != "Чоловіча")
            {
                throw new ArgumentException(
                    "Некоректне значення статі.");
            }

            if (!string.IsNullOrWhiteSpace(profile.BankCardLastFour))
            {
                string card = profile.BankCardLastFour.Trim();

                if (card.Length != 4 ||
                    !card.All(c => c >= '0' && c <= '9'))
                {
                    throw new ArgumentException(
                        "Вкажіть лише останні 4 цифри картки.");
                }
            }

            if (!string.IsNullOrEmpty(profile.NewPassword))
            {
                ValidatePassword(profile.NewPassword);
            }

            if (!string.IsNullOrEmpty(profile.NewRecoveryKeyword))
            {
                if (string.IsNullOrWhiteSpace(
                        profile.NewRecoveryKeyword) ||
                    profile.NewRecoveryKeyword.Length < 3 ||
                    profile.NewRecoveryKeyword.Length > 100)
                {
                    throw new ArgumentException(
                        "Нове ключове слово повинно містити від 3 до 100 символів.");
                }
            }
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8 ||
                password.Length > 128)
            {
                throw new ArgumentException(
                    "Пароль повинен містити від 8 до 128 символів.");
            }
        }

        private static void ValidateName(
            string name,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                name.Trim().Length < 2 ||
                name.Trim().Length > 100)
            {
                throw new ArgumentException(
                    $"{fieldName}: допустима довжина від 2 до 100 символів.");
            }
        }

        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                email.Trim().Length > 150 ||
                !MailAddress.TryCreate(email.Trim(), out var address) ||
                address.Address != email.Trim() ||
                !address.Host.Contains('.'))
            {
                throw new ArgumentException(
                    "Введіть коректну електронну адресу.");
            }
        }

        private static void ValidatePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return;
            }

            string value = phone.Trim();

            if (value.StartsWith("+"))
            {
                value = value[1..];
            }

            if (value.Length < 7 ||
                value.Length > 15 ||
                !value.All(c => c >= '0' && c <= '9'))
            {
                throw new ArgumentException(
                    "Введіть коректний номер телефону.");
            }
        }

        private static UserDto MapToDto(User user)
        {
            string? card = user.BankCardDetails;

            if (card == null ||
                card.Length != 4 ||
                !card.All(c => c >= '0' && c <= '9'))
            {
                card = null;
            }

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Gender = user.Gender,
                BankCardLastFour = card,
                PhotoPath = user.PhotoPath,
                Role = user.Role
            };
        }
    }
}
