using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class ShippingDetails
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string TrackingNumber { get; set; }
        [Required] public int FK_Delivery { get; set; }
        public string? DeliveryInstructions { get; set; }
        public string? PickupInstructions { get; set; }
        [Required] public double ShippingPrice { get; set; }
        public ShippingCarriers ShippingCarrier { get; set; } = null!;
        public DateOnly ShippingDate { get; set; }
        [ForeignKey("FK_Delivery")]
        public Location DeliveryLocation { get; set; } = new();
        public virtual ICollection<Location> PickupLocations { get; set; } = [];
    }
}
