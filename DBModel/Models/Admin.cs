using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBModel.Models
{
    [PrimaryKey("Id")]
    public class AppAdmin
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required] public int Id { get; }
        public User User { get; set; } = null!;
    }
}
