using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class CrearEvaluacionDto
    {
        [Required]
        public int AsignacionID { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre de la evaluación.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione el tipo de evaluación.")]
        [StringLength(30)]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [Range(1, 4, ErrorMessage = "El bimestre debe estar entre 1 y 4.")]
        public int Bimestre { get; set; }

        [Required]
        [Range(0.01, 100, ErrorMessage = "El peso debe estar entre 0.01 y 100.")]
        public decimal Peso { get; set; }

        public DateOnly? Fecha { get; set; }
    }
}
