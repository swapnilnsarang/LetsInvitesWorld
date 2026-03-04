using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class InviteTemplate
    {
        [Key, ForeignKey("Template")]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; } // image / video
        public string Category { get; set; }  // Wedding / Birthday / Corporate 
        public Template Template { get; set; }
    }

    public class TemplateDesignViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public decimal BasePrice { get; set; }

        public string Title { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; }
        public string Category { get; set; }

        public List<Template_Field> Fields { get; set; } = new List<Template_Field>();
    }

}
