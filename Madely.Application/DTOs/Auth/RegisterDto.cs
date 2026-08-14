using Madely.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.DTOs.Auth
{
    public class RegisterDto
    {
       public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }
    }
}
