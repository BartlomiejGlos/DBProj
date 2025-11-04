using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class OutsideAttribute
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int? Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<GPCClassificationAttributeJunction>? ClassificationAttributesJunction { get; set; } = [];
    }
}
