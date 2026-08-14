using StartupFunding.Application.DTOs.Auth;
using StartupFunding.Application.Interfaces;
using StartupFunding.Domain.Entities;
using StartupFunding.Domain.Interfaces;

namespace StartupFunding.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<string> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByUsernameAsync(loginDto.Username);
        if (user == null)
        {
            throw new Exception("Invalid username or password");
        }

        var passwordMatches = user.PasswordHash.StartsWith("$2", StringComparison.Ordinal)
            ? BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash)
            : string.Equals(user.PasswordHash, loginDto.Password, StringComparison.Ordinal);

        if (!passwordMatches)
        {
            throw new Exception("Invalid username or password");
        }

        return "fake-jwt-token-for-user-" + user.Username;
    }

    public async Task RegisterAsync(RegisterDto registerDto)
    {
        var user = new User
        {
            Username = registerDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = registerDto.Role
        };
        await _userRepository.AddAsync(user);
    }
}
