using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Models.Entities;

namespace AngularDemoAPI.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string email, int userId);
    }
}
