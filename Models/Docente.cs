using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Docentes")]
    public class Docente
    {
        [Key]
        public int DocenteID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [Required]
        [StringLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string DNI { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        [ForeignKey("UsuarioID")]
        public Usuario? Usuario { get; set; }
    }
}
