using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CocaColaMVC.DWH
{
    public class FactVenta
    {
        [Key]
        public int IdHecho { get; set; }
        public int IdTiempo { get; set; }
        public int IdProducto { get; set; }
        public int IdCliente { get; set; }
        public int IdCanal { get; set; }
        public int CantidadVendida { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal MontoTotalVenta { get; set; }
        [Column(TypeName = "decimal(12, 2)")]
        public decimal CostoTotal { get; set; }
        [Column(TypeName = "decimal(12, 2)")]
        public decimal MargenGanancia { get; set; }
    }
}
