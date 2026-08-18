using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos
{
    public class AlumnoEditarDto
    {
        public int AlumnoID { get; set; }

        public int UsuarioID { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Correo electrónico no válido.")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [StringLength(15)]
        public string DNI { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un grado.")]
        public int GradoID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sección.")]
        public int SeccionID { get; set; }

        [StringLength(150)]
        public string? NombreApoderado { get; set; }

        [StringLength(20)]
        public string? TelefonoApoderado { get; set; }
    }
}
