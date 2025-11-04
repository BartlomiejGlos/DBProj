using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [PrimaryKey("Id", ["FK_SellerDiscountsId", "FK_OrderDetailsId"])]
    public class AppliedDiscounts
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set;}
        [ForeignKey("SellerDiscounts")]
        public int? FK_SellerDiscountsId { get; set; }
        public int? FK_OrderDetailsId { get; set; }
        [ForeignKey("FK_SellerDiscountsId")]
        public SellerDiscounts? SellerDiscounts { get; set; } = null!;
        [ForeignKey("FK_OrderDetails")]
        public OrderDetails? OrderDetails { get; set; } = null!;
    }
}
