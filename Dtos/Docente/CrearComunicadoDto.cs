using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class CrearComunicadoDto
    {
        [Required]
        public int SeccionID { get; set; }

        [Required(ErrorMessage = "Ingrese el título.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el contenido.")]
        public string Contenido { get; set; } = string.Empty;

        public bool EsImportante { get; set; }

        public DateTime? FechaExpiracion { get; set; }
    }
}
