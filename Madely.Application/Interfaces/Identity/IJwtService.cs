using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Identity
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(AppUser user);
    }
}