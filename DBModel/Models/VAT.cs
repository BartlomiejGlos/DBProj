using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class VAT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public int FK_CountryId { get; set; }
        [Required] public double VATValue { get; set; }
        [Required] public string Juristdiction { get; set; }
        [Required] public string VATType { get; set; }
        [ForeignKey("FK_CountryId")]
        public virtual Country? Country { get; set; }
        public ICollection<ItemHeader>? RegisteredItems { get; set; }
    }
}
