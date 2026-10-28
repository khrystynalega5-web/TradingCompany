
namespace TradingCompany.Bll.Services
{
    public interface ICurrentUserSession
    {
        int? UserId { get; }

        string? Role { get; }

        bool IsAuthenticated { get; }

        void SignIn(int userId, string role);

        void SignOut();
    }
}
