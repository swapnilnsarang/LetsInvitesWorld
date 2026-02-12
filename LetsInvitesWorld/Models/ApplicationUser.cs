using Microsoft.AspNetCore.Identity;

namespace LetsInvitesWorld.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; }

        public string ProfileImagePath { get; set; }
    }

}
