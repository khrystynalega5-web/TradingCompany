namespace TradingCompany.DAL.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public string RecoveryKeyword { get; set; } = null!;
        public string? BankCardDetails { get; set; }
        public string? PhotoPath { get; set; }
        public string Role { get; set; } = "User";
    }
}