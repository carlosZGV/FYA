using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("AsignacionesDocente")]
    public class AsignacionDocente
    {
        [Key]
        public int AsignacionID { get; set; }

        [Required]
        public int DocenteID { get; set; }

        [Required]
        public int CursoID { get; set; }

        [Required]
        public int SeccionID { get; set; }

        [ForeignKey(nameof(DocenteID))]
        public Docente? Docente { get; set; }

        [ForeignKey(nameof(CursoID))]
        public Curso? Curso { get; set; }

        [ForeignKey(nameof(SeccionID))]
        public Seccion? Seccion { get; set; }

        public ICollection<Horario> Horarios { get; set; } = new List<Horario>();

        public ICollection<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();

        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}