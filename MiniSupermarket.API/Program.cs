using MiniSupermarket.API.Services;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var secret = builder.Configuration["JwtSettings:Secret"];
var key = !string.IsNullOrWhiteSpace(secret)
    ? new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
    : builder.Environment.IsDevelopment()
        ? new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32))
        : throw new InvalidOperationException("Cần cấu hình JwtSettings:Secret.");
const string issuer = "MiniSupermarket.API";
const string audience = "MiniSupermarket.WinForms";
var tokenSettings = new TokenValidationParameters
{
    ValidIssuer = issuer,
    ValidAudience = audience,
    IssuerSigningKey = key,
    ValidateIssuerSigningKey = true,
    ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero
};
builder.Services.AddSingleton(tokenSettings);
builder.Services.AddSingleton<StoreFiles>();
builder.Services.AddSingleton<AccountStore>();
builder.Services.AddSingleton<ReceiptStore>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = tokenSettings;
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var principal = context.Principal!;
                var account = context.HttpContext.RequestServices.GetRequiredService<AccountStore>()
                    .Find(principal.Identity?.Name);
                if (account is not { IsActive: true } || !principal.IsInRole(account.Role) ||
                    principal.FindFirst("session")?.Value != account.SessionId.ToString())
                    context.Fail("Phiên đăng nhập đã hết hiệu lực.");
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Siêu thị Mini Snack & Drink 24h", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Dán token nhận được sau khi đăng nhập."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        }] = Array.Empty<string>()
    });
});
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
