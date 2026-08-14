using System;
using StartupFunding.Application.DTOs.Auth;

namespace StartupFunding.Application.Validators
{
    public class LoginValidator
    {
        public static bool Validate(LoginDto dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Login details are required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                errorMessage = "Username is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                errorMessage = "Password is required.";
                return false;
            }

            return true;
        }
    }
}
