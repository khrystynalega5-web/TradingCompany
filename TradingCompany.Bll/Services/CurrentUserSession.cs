
namespace TradingCompany.Bll.Services
{
    public class CurrentUserSession : ICurrentUserSession
    {
        public int? UserId { get; private set; }

        public string? Role { get; private set; }

        public bool IsAuthenticated => UserId.HasValue;

        public void SignIn(int userId, string role)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Некоректний ідентифікатор користувача.");
            }

            UserId = userId;
            Role = role;
        }

        public void SignOut()
        {
            UserId = null;
            Role = null;
        }
    }
}
