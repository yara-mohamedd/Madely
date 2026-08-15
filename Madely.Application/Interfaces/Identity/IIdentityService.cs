using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Identity
{
    public interface IIdentityService
    {
        Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
            AppUser user,
            string password);

        Task<bool> AddToRoleAsync(
            AppUser user,
            string role);

        Task<AppUser?> FindByEmailAsync(string email);

        Task<bool> CheckPasswordAsync(
            AppUser user,
            string password);

        Task<string> GetUserRoleAsync(
            AppUser user);
    }
}