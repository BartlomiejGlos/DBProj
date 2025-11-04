using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class Delivery
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required]
        public int Id { get; set; }
        public int? FK_DeliveryTypeId { get; set; }
        public int? FK_UserId { get; set; }
        public string? TrackingNumber { get; set; }
        [ForeignKey("FK_DeliveryTypeId")]
        public ShippingDetails ShippingDetails { get; set; }
        [ForeignKey("FK_UserId")]
        public User User { get; set; } = null!;
        public DateTime EstimatedDelivery { get; set; }
        public DateTime? Delivered { get; set; }
    }
}
