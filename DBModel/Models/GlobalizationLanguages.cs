using Azure.Core.GeoJson;

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [Index(nameof(GlobalizationString), IsUnique = true, AllDescending =true)]
    public class GlobalizationLanguages
    {
        [Key]
        [Required] public int Id { get; set; }
        [Required] public string Language { get; set; }
        [Required] public string GlobalizationString { get; set; }
        public virtual ICollection<Item>? Items { get; set; } = [];
        public virtual ICollection<GPCClassifications> GPCClassificationLanguages { get; set; } = [];
        public virtual ICollection<GPCClassificationAttributeJunction> AttributeLanguages { get; set; } = [];

    }
}
