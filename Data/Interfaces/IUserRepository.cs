using AngularDemoAPI.Models.Entities;

namespace AngularDemoAPI.Data.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<int> CreateUserAsync(User user);
        Task UpdateLastLoginAsync(int userId);
        //Task UpdateRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiry);
        //Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}
