using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class DeliveryTypes
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public ushort Id { get; set; }
        [Required] public string Name { get; set; }
        public virtual ICollection<ShippingCarriers>? Carriers { get; set; }
    }
}
