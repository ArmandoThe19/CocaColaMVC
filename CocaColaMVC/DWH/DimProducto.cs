using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.DWH
{
    [Table("DimProducto")]
    public class DimProducto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdProducto { get; set; }
        [StringLength(100)]
        public string Nombre { get; set; }
        [StringLength(50)]
        public string Categoria { get; set; }
        [StringLength(2)]
        public string EsSaludable { get; set; }
        [StringLength(2)]
        public string EsSostenible { get; set; }
    }
}