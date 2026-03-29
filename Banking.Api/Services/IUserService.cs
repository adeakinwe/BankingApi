using Banking.Api.Models;

namespace Banking.Api.Services
{
    public interface IUserService
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<User> RegisterAsync(string fullName, string email, string password);
        Task<User?> AuthenticateAsync(string email, string password);
    }
}
