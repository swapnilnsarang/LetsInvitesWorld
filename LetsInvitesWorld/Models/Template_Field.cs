using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetsInvitesWorld.Models
{
    public class Template_Field
    {
        [Key]
        public Guid Id { get; set; }
        public Guid TemplateId { get; set; }
        [ForeignKey(nameof(TemplateId))]
        public Template Template { get; set; }
        public string FieldType { get; set; }
        public string FieldName { get; set; }
        public string DisplayLabel { get; set; }
        public bool IsRequired { get; set; }
        public bool IsMultiple { get; set; }
        public int SortOrder { get; set; }

        public decimal? PosX { get; set; }
        public decimal? PosY { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public string FontColor { get; set; }
        public int? FontSize { get; set; }
        public string FontFamily { get; set; }
        public string TextAlign { get; set; } = "left";
        public string VerticalAlign { get; set; } = "flex-start";
        public bool IsDeleted { get; set; }
    }
}
