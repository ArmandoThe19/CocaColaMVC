using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.DWH
{
    [Table("DimCliente")]
    public class DimCliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdCliente { get; set; }
        [StringLength(150)]
        public string Nombre { get; set; }
        [StringLength(50)]
        public string TipoCliente { get; set; }
        [StringLength(100)]
        public string Region { get; set; }
    }
}