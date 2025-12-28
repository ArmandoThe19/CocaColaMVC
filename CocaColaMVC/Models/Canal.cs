using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.Models
{
    [Table("Canales")]
    public class Canal
    {
        [Key]
        public int IdCanal { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }
    }
}