using Microsoft.AspNetCore.Identity;

namespace keeltekool.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Nimi { get; set; }
    }
}
