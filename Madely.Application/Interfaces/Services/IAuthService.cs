using Madely.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    
}
}
