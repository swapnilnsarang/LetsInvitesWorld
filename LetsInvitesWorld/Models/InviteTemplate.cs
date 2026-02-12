using System.ComponentModel.DataAnnotations;

namespace LetsInvitesWorld.Models
{
    public class InviteTemplate
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; } // image / video
        public string Category { get; set; }  // Wedding / Birthday / Corporate
    }

}
