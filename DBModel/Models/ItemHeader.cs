using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Runtime.CompilerServices;

namespace DBModel.Models
{

    //Add Biddingsystem?
    public class ItemHeader
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  
        [Key]
        [Required] public int Id { get; set; }
        [Required] public int FK_ItemId { get; set; }
        [Required] public bool VATLessSaleAvailable { get; set; }
        [Required] public string PostTitle { get; set; }
        public string? ThumbnailURL { get; set; }
        [Required] public bool ShipmentAvailable { get; set; }
        [Required] public string ItemAdress { get; set; }
        [Required] public double UnitPrice { get; set; }
        [Required] public DateTime ListedDate { get; set; }
        [Required] public DateTime DeListDate { get; set; }
        [Required] public int FK_VatId { get; set; }
        //principal navigation
        [ForeignKey("FK_ItemId")]
        public virtual Item Item { get; set; } = null!;
        //dependent navigation
        public virtual ICollection<Location> Locations { get; set; }
        public virtual ICollection<ShippingCarriers>? ShippingCarriers { get; set; }
        public virtual Seller Sellers { get; set; } = null!;
        [ForeignKey("FK_VatId")]
        public virtual ICollection<VAT>? RegisteredVATs { get; set; }
        public virtual ICollection<ItemsOrderQuantity> OrderQuantities { get; set; } = [];
        public virtual ICollection<ApplicableDiscountsItemHeaders>? ApplicableDiscounts { get; set; } = [];
    }
}

