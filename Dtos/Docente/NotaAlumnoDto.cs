using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class NotaAlumnoDto
    {
        public int AlumnoID { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        [Range(0, 20, ErrorMessage = "La nota debe estar entre 0 y 20.")]
        public decimal? NotaEvaluacion { get; set; }

        [StringLength(255)]
        public string? Observacion { get; set; }
    }
}
