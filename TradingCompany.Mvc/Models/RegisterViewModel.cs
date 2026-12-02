
using System.ComponentModel.DataAnnotations;

namespace TradingCompany.Mvc.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Введіть логін.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Логін: від 3 до 50 символів.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть пароль.")]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "Пароль: від 8 до 128 символів.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Підтвердіть пароль.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Паролі не збігаються.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть ім'я.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Ім'я: від 2 до 100 символів.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть прізвище.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Прізвище: від 2 до 100 символів.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть email.")]
        [EmailAddress(ErrorMessage = "Некоректний email.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [RegularExpression(@"^\+?[0-9]{7,15}$",
            ErrorMessage = "Телефон: від 7 до 15 цифр.")]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        [Required(ErrorMessage = "Введіть секретне слово.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Секретне слово: від 3 до 100 символів.")]
        public string RecoveryKeyword { get; set; } = string.Empty;
    }
}
