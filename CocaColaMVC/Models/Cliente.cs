using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.Models
{
    [Table("Clientes")] 
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreRazonSocial { get; set; }

        [StringLength(50)]
        public string TipoCliente { get; set; }

        [StringLength(100)]
        public string UbicacionGeografica { get; set; }
    }
}