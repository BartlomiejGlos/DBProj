using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    //Add Address/dropoff points and volume?
    public class ShippingCarriers
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string Name { get; set; }
        [Required] public string BookingApiUrl { get; set; }
        public virtual ICollection<ShippingDetails>? Details { get; set; }
        public virtual ICollection<DeliveryTypes>? DeliveryTypes { get; set; } 
        //Likely should add a principal navigation Property
    }
}
