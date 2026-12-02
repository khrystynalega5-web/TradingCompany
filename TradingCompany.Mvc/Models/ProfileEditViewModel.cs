
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TradingCompany.Mvc.Models
{
    public class ProfileEditViewModel : IValidatableObject
    {
        // Ім'я
        [Required(ErrorMessage = "Введіть ім'я.")]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        // Прізвище
        [Required(ErrorMessage = "Введіть прізвище.")]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        // Електронна пошта
        [Required(ErrorMessage = "Введіть email.")]
        [EmailAddress(ErrorMessage = "Некоректний email.")]
        public string Email { get; set; } = string.Empty;

        // Телефон
        [RegularExpression(@"^\+?[0-9]{7,15}$",
            ErrorMessage = "Некоректний номер телефону.")]
        public string? Phone { get; set; }

        // Адреса
        public string? Address { get; set; }

        // Стать
        public string? Gender { get; set; }

        // Останні 4 цифри банківської картки
        [RegularExpression(@"^[0-9]{4}$",
            ErrorMessage = "Вкажіть останні 4 цифри картки.")]
        public string? BankCardLastFour { get; set; }

        // Шлях до фотографії профілю
        public string? PhotoPath { get; set; }

        // Поточний пароль
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        // Новий пароль
        [DataType(DataType.Password)]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "Пароль: від 8 до 128 символів.")]
        public string? NewPassword { get; set; }

        // Нове секретне слово
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Секретне слово: від 3 до 100 символів.")]
        public string? NewRecoveryKeyword { get; set; }

        // Додаткова валідація
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            // Якщо змінюємо пароль або секретне слово,
            // потрібно ввести поточний пароль
            if ((!string.IsNullOrWhiteSpace(NewPassword) ||
                 !string.IsNullOrWhiteSpace(NewRecoveryKeyword)) &&
                string.IsNullOrWhiteSpace(CurrentPassword))
            {
                yield return new ValidationResult(
                    "Введіть поточний пароль для підтвердження.",
                    new[] { nameof(CurrentPassword) });
            }
        }
    }
}
