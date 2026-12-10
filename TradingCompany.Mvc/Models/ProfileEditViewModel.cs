
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TradingCompany.Mvc.Models
{
    public class ProfileEditViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Введіть ім'я.")]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть прізвище.")]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть email.")]
        [EmailAddress(ErrorMessage = "Некоректний email.")]
        public string Email { get; set; } = string.Empty;

        [RegularExpression(@"^\+?[0-9]{7,15}$",
            ErrorMessage = "Некоректний номер телефону.")]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? Gender { get; set; }

        [RegularExpression(@"^[0-9]{4}$",
            ErrorMessage = "Вкажіть останні 4 цифри картки.")]
        public string? BankCardLastFour { get; set; }

        public string? PhotoPath { get; set; }

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "Пароль: від 8 до 128 символів.")]
        public string? NewPassword { get; set; }

        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Секретне слово: від 3 до 100 символів.")]
        public string? NewRecoveryKeyword { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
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
