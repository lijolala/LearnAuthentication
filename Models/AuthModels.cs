namespace MultiPersonaApp.Models
{
    public class AppUser
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class AuthorizationConfig
    {
        public List<AppUser> Users { get; set; } = new();
        public Dictionary<string, List<string>> RolePermissions { get; set; } = new();
    }

    public class LoginViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ReturnUrl { get; set; }
    }
}
