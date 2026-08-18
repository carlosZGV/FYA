using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class CrearAnotacionDto
    {
        [Required]
        public int AsignacionID { get; set; }

        [Required]
        public int AlumnoID { get; set; }

        [Required]
        public DateOnly Fecha { get; set; } =
            DateOnly.FromDateTime(DateTime.Today);

        [Required]
        public string Tipo { get; set; } = "Negativa";

        [Required]
        public string Gravedad { get; set; } = "Leve";

        [Required(ErrorMessage = "Ingrese una descripción.")]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MedidaTomada { get; set; }
    }
}
