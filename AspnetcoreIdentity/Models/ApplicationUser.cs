using Microsoft.AspNetCore.Identity;

namespace AspnetcoreIdentity.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string City { get; set; }

        public string State { get; set; }
    }
}
