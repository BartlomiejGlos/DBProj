using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace DBModel.Models
{
    public class GPCClassifications
    {
        [Key]
        [Required] public int Id { get; set; }
        [Required] public long GPCID { get; set; }
        [Required] public string GPCName { get; set; }
        [Required] public string Description { get; set; }
        public virtual ICollection<GPCClassificationAttributeJunction>? Attributes { get; set; } = [];
        public virtual ICollection<AttributeItemJuction>? ItemClassAttribute { get; set; } = [];
        public virtual ICollection<GPCSelfJunction>? Parent { get; set; }
        public virtual ICollection<GPCSelfJunction>? Child { get; set; } = [];
        public virtual ICollection<GlobalizationLanguages>? GlobalizationLanguages { get; set; } = [];
    }
}
