using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class OrderDetails
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public int? FK_UserId { get; set; }
        [Required] public DateTime PurchaseDate { get; set; }
        [Required] public double PurchaseTotal { get; set; }
        [Required] public double DeliveryTotal { get; set; }
        [Required] public double AdditionalFees { get; set; }
        [Required] public double DiscountsTotal { get; set; } 
        [Required] public double TransactionTotal { get; set; }
        [MaxLength(1200)]
        public string? AdditionalFeesDescription { get; set; }
        //principal navigation
        [ForeignKey("FK_UserId")]
        public virtual User? Users { get; set; } = null!;
        public virtual ShippingDetails OrderShippingDetails { get; set; } = null!;
        //Dependent navigation
        public virtual ICollection<AppliedDiscounts>? Discounts { get; set; } = [];
        public virtual ICollection<ItemsOrderQuantity> ItemsOrderQuantities { get; set; } = [];
        public virtual ICollection<UserTransactions> UserTransactions { get; set; } = [];
    }
}
