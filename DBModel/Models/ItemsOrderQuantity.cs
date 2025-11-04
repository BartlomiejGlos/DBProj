using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [PrimaryKey("Id", ["FK_OrderDetailsId", "FK_ItemHeaderId"])]
    public class ItemsOrderQuantity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required]public int Id { get; set; }
        public int? FK_OrderDetailsId { get; set; }
        public int? FK_ItemHeaderId { get; set; }
        public int Quantity { get; set; }
        [ForeignKey("FK_ItemHeaderId")]
        public ItemHeader? ItemHeader { get; set; } = null!;
        [ForeignKey("FK_OrderDetailsId")]
        public OrderDetails? OrderDetails { get; set; } = null!;
    }
}
