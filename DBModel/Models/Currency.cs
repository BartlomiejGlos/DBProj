using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [Index(nameof(Name), IsUnique = true, IsDescending = [true])]
    public class Currency
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string Name { get; set; }
        [Required] public string PluralName { get; set; }
        [MaxLength(8)]
        [Required] public string Sign { get; set; }
        public virtual ICollection<Item>? Item { get; set; } = null!;
    }
}
