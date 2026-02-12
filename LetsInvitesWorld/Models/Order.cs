using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser ApplicationUser { get; set; }
        public decimal Amount { get; set; }
        public string OrderType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
