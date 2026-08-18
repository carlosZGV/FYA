using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Horarios")]
    public class Horario
    {
        [Key]
        public int HorarioID { get; set; }

        [Required]
        public int AsignacionID { get; set; }

        [Required]
        [StringLength(20)]
        public string DiaSemana { get; set; } = string.Empty;

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Required]
        public int AulaID { get; set; }

        [ForeignKey("AsignacionID")]
        public AsignacionDocente? Asignacion { get; set; }

        [ForeignKey("AulaID")]
        public Aula? Aula { get; set; }
    }
}
