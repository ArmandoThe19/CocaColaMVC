using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.Models
{
    [Table("Ventas")]
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }
        public int IdCanal { get; set; }

        public DateTime FechaVenta { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal TotalVenta { get; set; }
    }
}