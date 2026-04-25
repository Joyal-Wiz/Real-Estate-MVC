using Real_Estate.Models;

namespace Real_Estate.Services.Auth
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(string name, string email, string password, string role);
        Task<User> LoginAsync(string email, string password);
    }
}
