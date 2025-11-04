using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class UserTransactions
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public DateTime TransactionTime { get; set; }
        public byte? TransactionScore { get; set; }
        //navigation
        [ForeignKey("FK_SellerId")]
        public virtual Seller? Sellers { get; set; } = null!;
        [ForeignKey("FK_UserId")]
        public virtual User? Users { get; set; } = null!;
        [ForeignKey("FK_OrderDetailsId")]
        public virtual ICollection<OrderDetails>? OrderDetails { get; set; } = [];
    }
}
