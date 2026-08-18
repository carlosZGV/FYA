using System.ComponentModel.DataAnnotations;

namespace IE_FYA_Blackboard.Dtos
{
    public class DocenteRegistroDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100)]
        public string Password { get; set; } = "123456";

        [Required(ErrorMessage = "Nombres son obligatorios.")]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Apellidos son obligatorios.")]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email no válido.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Especialidad obligatoria.")]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "DNI es obligatorio.")]
        [StringLength(15)]
        public string DNI { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }
    }
}
