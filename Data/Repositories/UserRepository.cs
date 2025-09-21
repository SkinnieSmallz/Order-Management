using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Models.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AngularDemoAPI.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(IConfiguration configuration, ILogger<UserRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
            _logger = logger;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var parameters = new DynamicParameters();
                parameters.Add("@Email", email);

                var user = await connection.QuerySingleOrDefaultAsync<User>(
                    "sp_AuthenticateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email");
                throw;
            }
        }

        public async Task<int> CreateUserAsync(User user)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var parameters = new DynamicParameters();
                parameters.Add("@Email", user.Email);
                parameters.Add("@FirstName", user.FirstName);
                parameters.Add("@LastName", user.LastName);
                parameters.Add("@ContactNumber", user.ContactNumber);
                parameters.Add("@PasswordHash", user.PasswordHash);
                parameters.Add("@Salt", user.Salt);

                var result = await connection.QuerySingleAsync<int>(
                    "sp_CreateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
            catch (SqlException ex) when (ex.Message.Contains("User already exists"))
            {
                // Special case: SQL RAISERROR from sp_CreateUser
                _logger.LogWarning("Attempted to register duplicate email: {Email}", user.Email);
                throw new InvalidOperationException("User already exists.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                throw;
            }
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.ExecuteAsync(
                    "UPDATE Users SET LastLoginDate = GETUTCDATE() WHERE UserId = @UserId",
                    new { UserId = userId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last login");
            }
        }

        //public async Task UpdateRefreshTokenAsync(Guid userId, string refreshToken, DateTime expiry)
        //{
        //    try
        //    {
        //        using var connection = new SqlConnection(_connectionString);
        //        await connection.ExecuteAsync(
        //            "UPDATE Users SET RefreshToken = @RefreshToken, RefreshTokenExpiry = @Expiry WHERE UserId = @UserId",
        //            new { UserId = userId, RefreshToken = refreshToken, Expiry = expiry });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating refresh token");
        //        throw;
        //    }
        //}

        //public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        //{
        //    using var connection = new SqlConnection(_connectionString);
        //    return await connection.QuerySingleOrDefaultAsync<User>(
        //        "SELECT * FROM Users WHERE RefreshToken = @RefreshToken",
        //        new { RefreshToken = refreshToken });
        //}
    }
}
