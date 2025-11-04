using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class AttributeItemJuction
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [ForeignKey("ClassAttribute")]
        [Required] public int? FK_ClassAttributeJunction { get; set; }
        [ForeignKey("Item")]
        [Required] public int? FK_Item { get; set; }
        public virtual GPCClassificationAttributeJunction? ClassAttribute { get; set; } = null!;
        public virtual Item? Item { get; set; } = null!;
    }
}
