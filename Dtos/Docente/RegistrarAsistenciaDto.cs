using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class RegistrarAsistenciaDto
    {
        [Required]
        public int AsignacionID { get; set; }

        [Required]
        public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        public string CursoNombre { get; set; } = string.Empty;
        public string GradoSeccion { get; set; } = string.Empty;
        public bool TieneRegistroPrevio { get; set; }
        public List<AsistenciaAlumnoDto> Alumnos { get; set; } = new();
    }
}
