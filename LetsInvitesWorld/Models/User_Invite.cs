using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class User_Invite
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }

        public Guid TemplateId { get; set; }
        public Template Template { get; set; }

        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ExpireAt { get; set; }
        public string AccessType { get; set; }

        // ONE collection
        public ICollection<Invite_Field> InviteFields { get; set; }
    }

}
