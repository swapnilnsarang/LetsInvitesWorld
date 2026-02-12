using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class Invite_Field
    {
        [Key]
        public Guid Id { get; set; }

        // FK
        public Guid InviteId { get; set; }

        // Navigation (ONLY ONE)
        public User_Invite Invite { get; set; }

        public Guid TemplateFieldId { get; set; }

        public Template_Field TemplateField { get; set; }

        public string TextValue { get; set; }

        public string MediaUrl { get; set; }

        public int SortOrder { get; set; }

        public string ExtraMeta { get; set; }
    }

}
