using Microsoft.Extensions.Caching.Memory;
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
public class AuthController(TokenValidationParameters settings, AccountStore store, IMemoryCache sessions) : ControllerBase
{
    public record LoginRequest([Required] string Username, [Required, MaxLength(128)] string Password);

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var account = store.Authenticate(request.Username, request.Password);
        if (account == null)
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        var loginId = Guid.NewGuid().ToString("N");
        var expires = DateTime.UtcNow.AddHours(2);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.ValidIssuer,
            Audience = settings.ValidAudience,
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, account.Role), new Claim("session", account.SessionId.ToString()),
                new Claim("login_id", loginId)]),
            Expires = expires,
            SigningCredentials = new SigningCredentials(settings.IssuerSigningKey, SecurityAlgorithms.HmacSha256)
        });
        sessions.Set(loginId, account.Username, expires);
        return Ok(new { success = true, token = handler.WriteToken(token), account.Role, account.Username, account.FullName });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        sessions.Remove(User.FindFirst("login_id")!.Value);
        return NoContent();
    }
}
