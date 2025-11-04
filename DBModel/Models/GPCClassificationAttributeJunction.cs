using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class GPCClassificationAttributeJunction
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [ForeignKey("GPCClassification")]
        public int? FK_GPCId { get; set; }
        [ForeignKey("OutsideAttribute")]
        public int? FK_OutsideAttributeId { get; set; }
        public GPCClassifications? GPCClassification { get; set; } = null!;
        public OutsideAttribute? OutsideAttribute { get; set; } = null!;
        public ICollection<GlobalizationLanguages>? GlobalizationLanguages { get; set; } = [];
    }
}
