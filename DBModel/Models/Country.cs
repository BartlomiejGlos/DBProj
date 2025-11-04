using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    //users will select a country out of a number of this list, else bb.
    public class Country
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<VAT>? Vats { get; set; } = [];
        public virtual ICollection<OrderDetails>? OrderDetails { get; set; } = [];

    }
}
