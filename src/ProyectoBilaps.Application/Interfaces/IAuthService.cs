using ProyectoBilaps.Application.DTOs;

namespace ProyectoBilaps.Application.Interfaces;

public interface IAuthService
{
    Task<UserAuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserRegisterResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<UserAuthResponseDto> RefreshAsync(RefreshDto refreshDto);
    Task<bool> RevokeAsync(RevokeTokenDto revokeTokenDto);

    Task<bool> ForgotPasswordAsync(string dtoEmail);
    Task<bool> ResetPasswordAsync(string dtoToken, string dtoNewPassword);
}