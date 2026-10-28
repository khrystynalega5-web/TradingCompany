using TradingCompany.DAL.Models;

namespace TradingCompany.DAL.Repositories.Interface
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}