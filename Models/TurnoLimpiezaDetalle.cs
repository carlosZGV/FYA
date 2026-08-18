using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("TurnosLimpiezaDetalle")]
    public class TurnoLimpiezaDetalle
    {
        [Key]
        public int TurnoDetalleID { get; set; }

        [Required]
        public int TurnoID { get; set; }

        [Required]
        public int AlumnoID { get; set; }

        [ForeignKey(nameof(TurnoID))]
        public TurnoLimpieza? TurnoLimpieza { get; set; }

        [ForeignKey(nameof(AlumnoID))]
        public Alumno? Alumno { get; set; }
    }
}
