using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaColaMVC.DWH
{
    [Table("DimTiempo")]
    public class DimTiempo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdTiempo { get; set; }
        public DateTime Fecha { get; set; }
        public int Anio { get; set; }
        public int Trimestre { get; set; }
        [StringLength(20)]
        public string MesNombre { get; set; }
        [StringLength(20)]
        public string DiaSemana { get; set; }
    }
}