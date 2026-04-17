using Microsoft.AspNetCore.Identity;

namespace Todos.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string FullName { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public int? TokenVersion { get; set; } = 0;
    }
}
