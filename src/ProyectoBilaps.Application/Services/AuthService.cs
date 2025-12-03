using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProyectoBilaps.Application.DTOs;
using ProyectoBilaps.Application.Interfaces;
using ProyectoBilaps.Domain.Entities;
using ProyectoBilaps.Domain.Interfaces;

namespace ProyectoBilaps.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly IConfiguration _config;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    
    private readonly int _jwtMinutes = 20;
    private readonly int _refreshTokenDays = 7;
    
    
    public AuthService(IUsuarioRepository repository, IConfiguration config, IMapper mapper, IEmailService emailService)
    {
        _repository = repository;
        _config = config;
        _mapper = mapper;
        _emailService = emailService;
    }
    
    
    
    public async Task<UserAuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var users = await _repository.GetByEmailAsync(loginDto.Email);
        if(users == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, users.PasswordHash))
            throw new SecurityException("Credenciales incorrectas");
        
        // genera token + refresh y guafda en la db 

        return await GenerateTokensAsync(users);
    }

    public async Task<UserRegisterResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        if (registerDto == null)
            throw new ArgumentNullException("El cuerpo de la peticion no puede estar vacio");

        var users = await _repository.GetByEmailAsync(registerDto.Email);
        if (users != null) 
            throw new ArgumentException($"Ya existe un usuario con este correo {registerDto.Email}");

        var user = _mapper.Map<User>(registerDto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        await _repository.Add(user);

        return _mapper.Map<UserRegisterResponseDto>(user);
    }

    public async Task<UserAuthResponseDto> RefreshAsync(RefreshDto refreshDto)
    {
       if(refreshDto == null || string.IsNullOrEmpty(refreshDto.Token) || string.IsNullOrEmpty(refreshDto.RefreshToken))
           throw new ArgumentException("Token y refreshToken son requeridos.");
       
       // obtner claims aun cuando el token este expirado  

       var principal = getPrincipalFromExpireToken(refreshDto.Token);
       // all
       var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
       
       if (!int.TryParse(userIdClaim, out var userId))
           throw new SecurityException("Token invalido");
       
       var user = await _repository.GetById(userId);
       if (user == null)
           throw new SecurityException("Usuario no encontrado");
       
       // 2) Verificar que el refresh token coincide y no esté expirado
       if (user.RefreshToken != refreshDto.RefreshToken || user.RefreshTokenExpire <= DateTime.UtcNow)
           throw new SecurityException("Refresh token invalido o expirado");
       
       // 3) Generar nuevos tokens y guardar el nuevo refresh token
       return await GenerateTokensAsync(user);
       
    }

    public async Task<bool> RevokeAsync(RevokeTokenDto revokeTokenDto)
    {
        if(revokeTokenDto == null || string.IsNullOrEmpty(revokeTokenDto.Email))
            throw new ArgumentException("Email es requerido.");

        var user = await _repository.GetByEmailAsync(revokeTokenDto.Email);
        if (user == null) return false;
        
        // Invalidate refresh token
        user.RefreshToken = null;
        user.RefreshTokenExpire = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(user);
        return true;
    }
    
    // JWT 
    private JwtSecurityToken GenerateToken(User user)
    {
        // 1. Key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        // 2. Algoritmo
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        // 3. Claims
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.RoleId.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        // generar el jwt
        
        return new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtMinutes),
            signingCredentials:credentials
        );
    }
        // RefreshToken
        private string GenerateRefresh()
        {
            var array = new byte[32];
            using var rgn = RandomNumberGenerator.Create();
            rgn.GetBytes(array);
            return Convert.ToBase64String(array);
        }
        
    

        private ClaimsPrincipal getPrincipalFromExpireToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
                ValidateLifetime = false
            };

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,  StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityException("El token no es valido");

            return principal;
        }
        
        private async Task<UserAuthResponseDto> GenerateTokensAsync(User user)
        {
            var jwtToken = GenerateToken(user);
            var refresh =  GenerateRefresh();

            user.RefreshToken = refresh;
            user.RefreshTokenExpire = DateTime.UtcNow.AddDays(7);
            await _repository.Update(user);

            var response = _mapper.Map<UserAuthResponseDto>(user);

            var handelr = new JwtSecurityTokenHandler();
            response.Token = handelr.WriteToken(jwtToken);
        
            return response;
        }
        
        // Enviar correo para recupererar contraseña 

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null)
                return true;
            
            // generar tocken 

            var token = GeneratePasswordResetToken(user);
            
            // var frontendUrl = _config["Frontend:PasswordResetUrl"];
            // var resetUrl = $"{frontendUrl}?token={token}";
            var resetUrl = " enter email address   ";
            
            //cuerpo del correo 
            var html = $@"
                <h2>Restablecer contraseña</h2>
                <p>Haz clic en el enlace para cambiar tu contraseña:</p>
                <a href=""{resetUrl}"">Restablecer contraseña</a>
                <br/><br/>
                <p>Si no solicitaste esto, ignora el mensaje.</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email,
                "Restablecer contraseña",
                html
            );

            return true;
        }
        
        //  Resetear password 
        
        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            var userId = ValidatePasswordResetToken(token);

            if (userId == null)
                return false;

          
            var user = await _repository.GetById(userId.Value);
            if (user == null)
                return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            await _repository.Update(user);
            return true;
        }


        public int? ValidatePasswordResetToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                
                var userIdClaim = jwtToken.Claims.First(x => x.Type == "userId").Value;

                return int.Parse(userIdClaim);
            }
            catch
            {
                return null;
            }
        }
        private string GeneratePasswordResetToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("reset_user_id", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

}
