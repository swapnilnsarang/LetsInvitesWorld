using System.ComponentModel.DataAnnotations;

namespace LetsInvitesWorld.Models
{
    public class Template
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal BasePrice { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
