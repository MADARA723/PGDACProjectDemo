using System;
using System.Text.RegularExpressions;
using StartupFunding.Application.DTOs.Auth;

namespace StartupFunding.Application.Validators
{
    public class RegisterValidator
    {
        public static bool Validate(RegisterDto dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Registration details are required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Username) || dto.Username.Length < 3 || dto.Username.Length > 50)
            {
                errorMessage = "Username must be between 3 and 50 characters.";
                return false;
            }

            if (!Regex.IsMatch(dto.Username, @"^[a-zA-Z0-9_-]+$"))
            {
                errorMessage = "Username can only contain letters, numbers, underscores, and hyphens.";
                return false;
            }

            if (string.IsNullOrEmpty(dto.Password) || dto.Password.Length < 8)
            {
                errorMessage = "Password must be at least 8 characters long.";
                return false;
            }

            if (!Regex.IsMatch(dto.Password, @"[A-Z]"))
            {
                errorMessage = "Password must contain at least one uppercase letter (A-Z).";
                return false;
            }

            if (!Regex.IsMatch(dto.Password, @"[a-z]"))
            {
                errorMessage = "Password must contain at least one lowercase letter (a-z).";
                return false;
            }

            if (!Regex.IsMatch(dto.Password, @"[0-9]"))
            {
                errorMessage = "Password must contain at least one numeric digit (0-9).";
                return false;
            }

            if (!Regex.IsMatch(dto.Password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            {
                errorMessage = "Password must contain at least one special character.";
                return false;
            }

            return true;
        }
    }
}
