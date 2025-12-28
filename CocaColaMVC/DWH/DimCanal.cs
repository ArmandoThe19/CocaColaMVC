using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.DWH
{
    [Table("DimCanal")]
    public class DimCanal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCanal { get; set; }
        [StringLength(50)]
        public string NombreCanal { get; set; }
    }
}