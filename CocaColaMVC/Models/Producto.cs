using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CocaColaMVC.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }
        [Required]
        public string Nombre { get; set; }
        public int IdCategoria { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PrecioUnitario { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal CostoProduccion { get; set; }
        public bool EsSaludable { get; set; } 
        public bool EsSostenible { get; set; }
        public int Stock { get; set; }
    }
}
