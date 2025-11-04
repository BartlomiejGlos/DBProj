using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [Index(nameof(UserPhoneNumber), IsUnique = true)]
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Required] public string UserEmail { get; set; }
        [Required] public string UserPhoneNumber { get; set; }
        [Required] public bool ISBuisness { get; set; }
        [Required] public string password { get; set; }
        public bool? Deleted { get; set; }
        //ref to princ
        public Seller? Seller { get; set; }
        public virtual ICollection<Location>? Locations { get; set; } = [];
        public virtual ICollection<Delivery>? Deliveries { get; set; } = [];
        public virtual ICollection<OrderDetails>? OrderDetails { get; set; } = [];
        public virtual ICollection<UserTransactions> Transactions { get; set; }
    }
}
