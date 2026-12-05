using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(TokenValidationParameters settings) : ControllerBase
{
    public record LoginRequest(string Username, string Password);

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        string? role = request.Username switch
        {
            "admin" => "Admin",
            "cashier" => "Cashier",
            _ => null
        };
        if (role is null || request.Password != "123456")
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.ValidIssuer,
            Audience = settings.ValidAudience,
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, request.Username), new Claim(ClaimTypes.Role, role)]),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(settings.IssuerSigningKey, SecurityAlgorithms.HmacSha256)
        });
        return Ok(new { success = true, token = handler.WriteToken(token), role });
    }
}
