using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace DBModel.Models
{
    /// <summary>
    /// DO NOT! EXECEVATE BY ITEM AND PUSH TO PRESENTATION!
    /// QUERY BY GPC!
    /// </summary>
    public class Item
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  
        [Key]
        [Required] public int? Id { get; set; }
        [Required] public string GUID { get; set; }
        [Required] public string ItemName { get; set; }
        [Required] public string MediaSetURL { get; set; }
        [Required] public string ItemSpecificDescription { get; set; }
        [Required] public int UnitStock { get; set; }
        public int? ItemsPerUnit { get; set; }
        //refs to princ
        public virtual ICollection<AttributeItemJuction>? ItemFamily { get; set; } = [];
        //ref to depend
        public virtual ICollection<ItemHeader>? ItemHeader { get; set; } = [];
        public virtual ICollection<Currency>? Currencies { get; set; }
        public virtual ICollection<GlobalizationLanguages>? GlobalizationLanguages { get; set; }
    }
}
