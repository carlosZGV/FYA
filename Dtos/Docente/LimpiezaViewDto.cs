using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class LimpiezaViewDto
    {
        [Required]
        public int SeccionID { get; set; }

        public string GradoSeccion { get; set; } = string.Empty;

        [Required]
        public DateOnly Fecha { get; set; } =
            DateOnly.FromDateTime(DateTime.Today);

        public List<int> AlumnosSeleccionados { get; set; } = new();

        public List<AlumnoLimpiezaDto> AlumnosDisponibles { get; set; } = new();

        public List<TurnoLimpiezaDto> TurnosRegistrados { get; set; } = new();
    }
}
