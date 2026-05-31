using MultiPersonaApp.Models;
using System.Text.Json;

namespace MultiPersonaApp.Services
{
    public class AuthorizationConfigService
    {
        private readonly AuthorizationConfig _config;

        public AuthorizationConfigService(IConfiguration configuration)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "authorization.json");
            var json = File.ReadAllText(path);
            _config = JsonSerializer.Deserialize<AuthorizationConfig>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new AuthorizationConfig();
        }

        public AppUser? ValidateUser(string username, string password)
        {
            return _config.Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }

        public List<string> GetPermissions(string role)
        {
            return _config.RolePermissions.TryGetValue(role, out var perms) ? perms : new List<string>();
        }

        public bool HasPermission(string role, string permission)
        {
            return GetPermissions(role).Contains(permission);
        }

        public IEnumerable<AppUser> GetAllUsers() => _config.Users;
    }
}
