using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class DiscountTargets
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string TargetPropertyName { get; set; }
        public ICollection<SellerDiscounts>? SellerDiscounts { get; set; }
    }
}
