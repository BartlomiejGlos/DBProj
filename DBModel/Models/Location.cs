using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    public class Location
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required] public int Id { get; set; }
        [Required] public int FK_CountryId {get;set;}
        public double Longitude { get; set; }
        public double Lattitude { get; set; }
        [Required] public string Adress { get; set; }
        public virtual Country Country { get; set; } = null!;
        public virtual ICollection<ItemHeader>? ItemHeaders { get; set; }
        public virtual ICollection<User>? Users { get; set; } = null;
    }
}
