using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("AnotacionesConducta")]
    public class AnotacionConducta
    {
        [Key]
        public int AnotacionID { get; set; }

        [Required]
        public int AlumnoID { get; set; }

        [Required]
        public int DocenteID { get; set; }

        public int? AsignacionID { get; set; }

        [Required]
        public DateOnly Fecha { get; set; }

        [Required]
        [StringLength(20)]
        public string Tipo { get; set; } = "Negativa";

        [Required]
        [StringLength(20)]
        public string Gravedad { get; set; } = "Leve";

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MedidaTomada { get; set; }

        public DateTime FechaRegistro { get; set; }

        [ForeignKey(nameof(AlumnoID))]
        public Alumno? Alumno { get; set; }

        [ForeignKey(nameof(DocenteID))]
        public Docente? Docente { get; set; }

        [ForeignKey(nameof(AsignacionID))]
        public AsignacionDocente? AsignacionDocente { get; set; }
    }
}
