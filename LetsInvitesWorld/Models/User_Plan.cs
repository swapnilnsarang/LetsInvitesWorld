using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Numerics;
using System.Threading.Tasks;

namespace LetsInvitesWorld.Models
{
    public class User_Plan
    {
        [Key]
        public Guid Id { get; set; }
        public Guid PlanId { get; set; }
        [ForeignKey(nameof(PlanId))]
        public Plan Plans { get; set; }
        public bool Status { get; set; }
        public DateTime? PlanExpiresAt { get; set; }
    }
}
