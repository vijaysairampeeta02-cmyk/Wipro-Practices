using Microsoft.AspNetCore.Identity;

namespace YourNamespace.Models
{
    public class ApplicationUser : IdentityUser
    {
        // add additional profile fields if needed
        public string FullName { get; set; }
    }
}
