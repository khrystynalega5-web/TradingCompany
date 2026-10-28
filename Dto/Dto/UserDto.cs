
namespace TradingCompany.Dto
{
    public class UserDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? Gender { get; set; }

        public string? BankCardLastFour { get; set; }

        public string? PhotoPath { get; set; }

        public string Role { get; set; } = "User";
    }
}
