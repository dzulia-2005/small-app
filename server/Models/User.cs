using Microsoft.AspNetCore.Identity;

namespace server.Models
{
    public class User : IdentityUser<Guid>
    {
        public string Name {get;set;} = "";
        public string LastName {get;set;} = "";
        public string? RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpires { get; set; }
        
        public List<Blog> Blogs {get;set;} = new();
    }
}