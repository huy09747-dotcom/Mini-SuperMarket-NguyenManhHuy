using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClientService
{
    public static HttpClient Client { get; } = new() { BaseAddress = new Uri("https://localhost:7213/api/") };

    private record LoginResult(string Token, string Role, string Username, string FullName);

    public static async Task<bool> LogoutAsync()
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var response = await Client.PostAsync("auth/logout", null, timeout.Token);
            return response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.Unauthorized;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            return false;
        }
        finally
        {
            Client.DefaultRequestHeaders.Authorization = null;
            SessionManager.Clear();
        }
    }

    public static async Task<bool> LoginAsync(string username, string password)
    {
        using var response = await Client.PostAsJsonAsync("auth/login", new { username, password });
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return false;

        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResult>();
        if (login is null || string.IsNullOrWhiteSpace(login.Token) || string.IsNullOrWhiteSpace(login.Role))
            throw new InvalidDataException("API trả về thông tin đăng nhập không đầy đủ.");

        SessionManager.Start(login.Token, login.Role, login.Username, login.FullName);
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return true;
    }
}
