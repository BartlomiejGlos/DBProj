using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class Seller
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [ForeignKey("User")]
        [Required] public int Fk_UserId { get; set; }
        [Required] public char SellerScore { get; set; }
        public User User { get; set; } = null!;
        public virtual ICollection<ItemHeader>? ItemHeaders { get; set; } = [];
        public virtual ICollection<SellerDiscounts>? Discounts { get; set; } = [];
        public virtual ICollection<UserTransactions>? Transactions { get; set; } = [];
    }
}
