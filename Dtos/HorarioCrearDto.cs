using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos
{
    public class HorarioCrearDto
    {
        [Required(ErrorMessage = "Seleccione el Docente.")]
        public int DocenteID { get; set; }

        [Required(ErrorMessage = "Seleccione el Curso a dictar.")]
        public int CursoID { get; set; }

        [Required(ErrorMessage = "Seleccione el Día.")]
        public string DiaSemana { get; set; } = "Lunes";

        [Required(ErrorMessage = "Hora inicio obligatoria.")]
        public TimeSpan HoraInicio { get; set; } = new TimeSpan(8, 0, 0);

        [Required(ErrorMessage = "Hora fin obligatoria.")]
        public TimeSpan HoraFin { get; set; } = new TimeSpan(9, 30, 0);

        [Required(ErrorMessage = "Seleccione el Aula.")]
        public int AulaID { get; set; }
    }
}
