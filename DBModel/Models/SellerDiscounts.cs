using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class SellerDiscounts
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string DiscountCode { get; set; }
        [ForeignKey("ApplicableItemHeaders.Id")]
        [Required] public int FK_ApplicableItemHeaders { get; set; }
        [Required] public double DiscountAmount { get; set; }
        [Required] public bool IsPercantageDiscount { get; set; }
        [Required] public int DicountTargetId { get; set; }
        [Required] public DateTime ApplicableTimeStart { get; set; }
        [Required] public DateTime ApplicableTimeEnd { get; set; }
        [Required] public int? Applicable { get; set; }
        public virtual ICollection<Seller> Sellers { get; set; } = [];
        public virtual ICollection<ApplicableDiscountsItemHeaders> ApplicableDiscounts { get; set; } = [];
        public virtual ICollection<AppliedDiscounts> AppliedDiscounts { get; set; } 
        [ForeignKey("DiscountTargetId")]
        public DiscountTargets DiscountTarget { get; set; } = null!;
    }
}
