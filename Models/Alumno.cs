using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Alumnos")]
    public class Alumno
    {
        [Key]
        public int AlumnoID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [Required]
        public int GradoID { get; set; }

        [Required]
        public int SeccionID { get; set; }

        [Required]
        [StringLength(15)]
        public string DNI { get; set; } = string.Empty;

        public DateTime? FechaNacimiento { get; set; }

        [StringLength(150)]
        public string? NombreApoderado { get; set; }

        [StringLength(20)]
        public string? TelefonoApoderado { get; set; }

        [ForeignKey("UsuarioID")]
        public Usuario? Usuario { get; set; }

        [ForeignKey("GradoID")]
        public Grado? Grado { get; set; }

        [ForeignKey("SeccionID")]
        public Seccion? Seccion { get; set; }

        public ICollection<Notas> Notas { get; set; } = new List<Notas>();

        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();

        public ICollection<AnotacionConducta> AnotacionesConducta { get; set; } = new List<AnotacionConducta>();

        public ICollection<TurnoLimpiezaDetalle> TurnosLimpiezaDetalle { get; set; } = new List<TurnoLimpiezaDetalle>();
    }
}
