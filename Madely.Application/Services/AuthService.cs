using Madely.Application.DTOs.Auth;
using Madely.Application.Interfaces.Identity;
using Madely.Application.Interfaces.Services;
using Madely.Domain.Entities;

namespace Madely.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IIdentityService _identityService;
        private readonly IJwtService _jwtService;

        public AuthService(
            IIdentityService identityService,
            IJwtService jwtService)
        {
            _identityService = identityService;
            _jwtService = jwtService;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var user = new AppUser
            {
                Name = dto.Name,
                Email = dto.Email,
                UserName = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _identityService.CreateUserAsync(
                user,
                dto.Password);

            if (!result.Success)
            {
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors));
            }

            var roleName = dto.Role.ToString();

            var roleAdded =
                await _identityService.AddToRoleAsync(
                    user,
                    roleName);

            if (!roleAdded)
            {
                throw new InvalidOperationException(
                    "Failed to assign user role.");
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user =
                await _identityService.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Invalid email or password.");
            }

            var passwordValid =
                await _identityService.CheckPasswordAsync(
                    user,
                    dto.Password);

            if (!passwordValid)
            {
                throw new InvalidOperationException(
                    "Invalid email or password.");
            }

            var role =
                await _identityService.GetUserRoleAsync(user);

            var token =
                await _jwtService.GenerateTokenAsync(user);

            return new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Role = role
            };
        }
    }
}