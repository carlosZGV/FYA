using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Asistencias")]
    public class Asistencia
    {
        [Key]
        public int AsistenciaID { get; set; }

        [Required]
        public int AlumnoID { get; set; }

        [Required]
        public int AsignacionID { get; set; }

        [Required]
        public DateOnly Fecha { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Presente";

        [StringLength(255)]
        public string? Observacion { get; set; }

        [ForeignKey(nameof(AlumnoID))]
        public Alumno? Alumno { get; set; }

        [ForeignKey(nameof(AsignacionID))]
        public AsignacionDocente? AsignacionDocente { get; set; }
    }
}