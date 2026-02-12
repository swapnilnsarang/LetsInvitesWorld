using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class Order_Item
    {
        [Key]
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public Order Orders { get; set; }
        public Guid TemplateId { get; set; }
        [ForeignKey(nameof(TemplateId))]
        public Template Templates { get; set; }
        public Guid InviteId { get; set; }
        [ForeignKey(nameof(InviteId))]
        public User_Invite User_Invites { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
