using Microsoft.VisualBasic.FileIO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace LetsInvitesWorld.Models
{
    public class Template_Field
    {
        [Key]
        public Guid Id { get; set; }
        public Guid TemplateId { get; set; }
        [ForeignKey(nameof(TemplateId))]
        public Template Templates { get; set; }
        public string FieldType { get; set; }
        public string FieldName { get; set; }
        public string DisplayLabel { get; set; }
        public bool IsRequired { get; set; }
        public bool IsMultiple { get; set; }
        public int SortOrder { get; set; }
    }
}
