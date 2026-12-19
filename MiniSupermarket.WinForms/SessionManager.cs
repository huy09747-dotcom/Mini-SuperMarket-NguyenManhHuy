namespace MiniSupermarket.WinForms;

internal static class SessionManager
{
    public static string JwtToken { get; private set; } = "";
    public static string CurrentRole { get; private set; } = "";

    public static string CurrentUsername { get; private set; } = "";
    public static string FullName { get; private set; } = "";

    public static void Clear()
    {
        JwtToken = string.Empty;
        CurrentRole = string.Empty;
        CurrentUsername = FullName = string.Empty;
    }

    public static void Start(string token, string role, string username, string fullName)
    {
        JwtToken = token;
        CurrentRole = role;
        CurrentUsername = username;
        FullName = fullName;
    }
}
