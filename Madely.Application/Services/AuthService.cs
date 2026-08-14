using Madely.Application.DTOs.Auth;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Services
{
    public class AuthService : IAuthService
    {

        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public Task RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
