using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.Models
{
    [Table("DetalleVentas")] //
    public class DetalleVenta
    {
        [Key]
        public int IdDetalle { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal SubTotal { get; set; }
    }
}