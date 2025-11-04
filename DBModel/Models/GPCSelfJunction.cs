using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class GPCSelfJunction
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required]
        public int Id { get; set; }
        [ForeignKey("Child")]
        public int? FK_ChildId { get; set; }
        [ForeignKey("Parent")]
        public int? FK_ParentId { get; set; }
        public GPCClassifications? Parent { get; set; } = null!;
        public GPCClassifications? Child { get; set; } = null!;
    }
}
