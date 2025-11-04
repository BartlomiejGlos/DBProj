using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [PrimaryKey("Id", ["FK_SellerDiscountsId", "FK_ItemHeaderId"])]
    public class ApplicableDiscountsItemHeaders
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public int? FK_SellerDiscountsId { get; set; }
        [Required] public int? FK_ItemHeaderId { get; set; }
        [ForeignKey("FK_SellerDiscountsId")]
        public ItemHeader? ItemHeader { get; set; } = null!;
        [ForeignKey("FK_SellerDiscountsId")]
        public SellerDiscounts? SellerDiscounts { get; set; } = null!;
    }
}
