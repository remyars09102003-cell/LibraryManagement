using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    internal class User
    {
        public object Username { get; internal set; }
        public string PasswordHash { get; internal set; }
        public object Id { get; internal set; }
        public ClaimsIdentity? Role { get; internal set; }

        
    }
}