using Madely.Application.Interfaces.Identity;
using Madely.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Madely.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;

        public IdentityService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<(bool Success, IEnumerable<string> Errors)> CreateUserAsync(
            AppUser user,
            string password)
        {
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
                return (true, Enumerable.Empty<string>());

            var errors = result.Errors.Select(e => e.Description);

            return (false, errors);
        }

        public async Task<bool> AddToRoleAsync(
            AppUser user,
            string role)
        {
            var result = await _userManager.AddToRoleAsync(user, role);

            return result.Succeeded;
        }

        public async Task<AppUser?> FindByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<bool> CheckPasswordAsync(
            AppUser user,
            string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<string> GetUserRoleAsync(
            AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return roles.FirstOrDefault() ?? string.Empty;
        }
    }
}