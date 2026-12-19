using MiniSupermarket.API.Services;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(TokenValidationParameters settings, AccountStore store) : ControllerBase
{
    public record LoginRequest([Required] string Username, [Required, MaxLength(128)] string Password);

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var account = store.Authenticate(request.Username, request.Password);
        if (account == null)
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.ValidIssuer,
            Audience = settings.ValidAudience,
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, account.Role), new Claim("session", account.SessionId.ToString())]),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(settings.IssuerSigningKey, SecurityAlgorithms.HmacSha256)
        });
        return Ok(new { success = true, token = handler.WriteToken(token), account.Role, account.Username, account.FullName });
    }
}
