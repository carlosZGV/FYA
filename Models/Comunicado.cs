using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Comunicados")]
    public class Comunicado
    {
        [Key]
        public int ComunicadoID { get; set; }

        [Required]
        public int DocenteID { get; set; }

        [Required]
        public int SeccionID { get; set; }

        [Required]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Contenido { get; set; } = string.Empty;

        public bool EsImportante { get; set; }

        public DateTime FechaPublicacion { get; set; }

        public DateTime? FechaExpiracion { get; set; }

        public bool Activo { get; set; } = true;

        [ForeignKey(nameof(DocenteID))]
        public Docente? Docente { get; set; }

        [ForeignKey(nameof(SeccionID))]
        public Seccion? Seccion { get; set; }
    }
}
