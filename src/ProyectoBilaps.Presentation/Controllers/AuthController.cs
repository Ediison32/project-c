using Microsoft.AspNetCore.Mvc;
using ProyectoBilaps.Application.DTOs;
using ProyectoBilaps.Application.Interfaces;


namespace ProyectoBilaps.Presentation.Controllers
{
    [ApiController]
    [Route("api/auth/")]
    public class AuthController : ControllerBase
    {
        private readonly  IAuthService _authService;

        public AuthController( IAuthService authService)
        {
            _authService = authService;
        }

        
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);

                if (result == null)
                    return BadRequest("No se pudo registrar el usuario.");

                return Ok(result); // <-- Debe devolver UserRegisterResponseDto
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);

                if (result == null)
                    return Unauthorized("Credenciales incorrectas.");

                return Ok(result); // <-- Debe devolver UserAuthResponseDto
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto request)
        {
            var result = await _authService.RefreshAsync(request);

            if (result == null)
                return Unauthorized("Refresh Token inválido.");

            return Ok(result); // <-- Debe devolver UserAuthResponseDto de nuevo
        }
        
        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke([FromBody] RevokeTokenDto request)
        {
            var result = await _authService.RevokeAsync(request);

            if (!result)
                return BadRequest("No se pudo revocar el token.");

            return Ok("Token revocado correctamente.");
        }
        
        // para ensayo 
        
            [HttpPost("forgot-password")]
            public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
            {
                var ok = await _authService.ForgotPasswordAsync(dto.Email);
                return Ok(new { message = "Si el correo existe, se ha enviado un link de recuperación." });
            }

            [HttpPost("reset-password")]
            public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
            {
                var ok = await _authService.ResetPasswordAsync(dto.Token, dto.NewPassword);

                if (!ok)
                    return BadRequest(new { message = "Token inválido o expirado" });

                return Ok(new { message = "Contraseña actualizada correctamente" });
            }
        }

        
}

