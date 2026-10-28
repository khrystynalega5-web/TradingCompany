
namespace TradingCompany.Dto
{
    public class UpdateProfileDto
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? Gender { get; set; }

        public string? BankCardLastFour { get; set; }

        public string? PhotoPath { get; set; }

        public string? CurrentPassword { get; set; }

        public string? NewPassword { get; set; }

        public string? NewRecoveryKeyword { get; set; }
    }
}
