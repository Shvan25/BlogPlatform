using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Business.Interfaces;
using BlogPlatform.Core.DTOs;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BlogPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public AuthController(IUserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Проверяем аутентификацию
                var isAuthenticated = await _userService.AuthenticateAsync(loginDto.Username, loginDto.Password);

                if (!isAuthenticated)
                    return Unauthorized(new { message = "Invalid username or password" });

                // Получаем пользователя с ролями
                var user = await _userService.GetUserByUsernameAsync(loginDto.Username);
                if (user == null)
                    return Unauthorized(new { message = "User not found" });

                // Получаем роли пользователя
                var roles = await _userService.GetUserRolesAsync(user.Id);

                // Создаем claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("fullname", user.FullName ?? string.Empty)
                };

                // Добавляем роли в claims
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                // Создаем JWT токен
                var token = GenerateJwtToken(claims);

                return Ok(new AuthResponseDTO
                {
                    Token = token,
                    User = user,
                    Roles = roles,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during authentication", error = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserDTO userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdUser = await _userService.CreateUserAsync(userDto);

                // Автоматически логиним после регистрации
                var loginDto = new LoginDTO
                {
                    Username = userDto.Username,
                    Password = userDto.Password
                };

                return await Login(loginDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while registering the user", error = ex.Message });
            }
        }

        private string GenerateJwtToken(List<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"] ?? "super_secret_key_1234567890!@#$%^&*()"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "BlogPlatform",
                audience: _configuration["Jwt:Audience"] ?? "BlogPlatformUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}