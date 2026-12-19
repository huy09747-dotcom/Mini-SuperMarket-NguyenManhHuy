using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/users"), Authorize(Roles = "Admin")]
public class UsersController(AccountStore store) : ControllerBase
{
    public record NewUser(
        [Required, RegularExpression(@"^[a-zA-Z0-9_]{3,32}$", ErrorMessage = "Tài khoản gồm 3–32 chữ cái, chữ số hoặc dấu gạch dưới.")] string Username,
        [Required, StringLength(100)] string FullName,
        [Required, RegularExpression("^(Admin|Cashier|Warehouse)$")] string Role,
        [Required, StringLength(128, MinimumLength = 6)] string Password);

    public record PasswordChange([Required, StringLength(128, MinimumLength = 6)] string Password);
    public record StatusChange([Required] bool? IsActive);

    [HttpGet]
    public IActionResult List() => Ok(store.List().Select(a => new { a.Username, a.FullName, a.Role, a.IsActive }));

    [HttpPost]
    public IActionResult Create(NewUser input) =>
        store.Create(input.Username, input.FullName.Trim(), input.Role, input.Password)
            ? StatusCode(201) : Conflict(new { message = "Tên đăng nhập đã tồn tại." });

    [HttpPut("{username}/password")]
    public IActionResult ResetPassword(string username, PasswordChange input) =>
        store.Update(username, password: input.Password) ? NoContent() : NotFound();

    [HttpPut("{username}/status")]
    public IActionResult SetStatus(string username, StatusChange input)
    {
        if (username.Equals(User.Identity!.Name, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Bạn không thể khóa tài khoản đang sử dụng." });
        return store.Update(username, active: input.IsActive) ? NoContent() : NotFound();
    }
}
