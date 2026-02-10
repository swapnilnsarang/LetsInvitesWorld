namespace LetsInvitesWorld.Models
{
    public class InviteTemplate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; } // image / video
        public string Category { get; set; }  // Wedding / Birthday / Corporate
    }

}
