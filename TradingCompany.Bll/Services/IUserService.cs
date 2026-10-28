
using TradingCompany.Dto;

namespace TradingCompany.Bll.Services
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(string username, string password);

        Task<bool> RegisterAsync(RegisterUserDto newUser);

        Task<UserDto?> GetCurrentUserAsync();

        Task<UserDto> UpdateProfileAsync(UpdateProfileDto profile);

        void Logout();
    }
}
