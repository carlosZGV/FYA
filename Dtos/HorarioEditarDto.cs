using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos
{
    public class HorarioEditarDto
    {
        [Required]
        public int HorarioID { get; set; }

        [Required(ErrorMessage = "Seleccione el Docente.")]
        public int DocenteID { get; set; }

        [Required(ErrorMessage = "Seleccione el Curso a dictar.")]
        public int CursoID { get; set; }

        [Required(ErrorMessage = "Seleccione el Día.")]
        public string DiaSemana { get; set; } = "Lunes";

        [Required(ErrorMessage = "Hora inicio obligatoria.")]
        public TimeSpan HoraInicio { get; set; }

        [Required(ErrorMessage = "Hora fin obligatoria.")]
        public TimeSpan HoraFin { get; set; }

        [Required(ErrorMessage = "Seleccione el Aula.")]
        public int AulaID { get; set; }
    }
}
