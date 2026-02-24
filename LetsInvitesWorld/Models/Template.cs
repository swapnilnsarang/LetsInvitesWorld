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
        public InviteTemplate InviteTemplate { get; set; }
        public ICollection<Template_Field> Template_Fields { get; set; }
    }

    public class CreateTemplateVM
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal BasePrice { get; set; }
        public bool Status { get; set; }

        public IFormFile MediaFile { get; set; }

        public List<TemplateFieldVM> Fields { get; set; }
    }

    public class TemplateFieldVM
    {
        public string FieldType { get; set; }
        public string FieldName { get; set; }
        public string DisplayLabel { get; set; }
        public bool IsRequired { get; set; }
        public bool IsMultiple { get; set; }
    }

}
