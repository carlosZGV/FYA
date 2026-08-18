using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Notas")]
    public class Notas
    {
        [Key]
        public int NotaID { get; set; }

        [Required]
        public int AlumnoID { get; set; }

        [Required]
        public int EvaluacionID { get; set; }

        [Required]
        [Range(0, 20)]
        [Column(TypeName = "decimal(4,2)")]
        public decimal NotaEvaluacion { get; set; }

        [StringLength(255)]
        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }

        [ForeignKey(nameof(AlumnoID))]
        public Alumno? Alumno { get; set; }

        [ForeignKey(nameof(EvaluacionID))]
        public Evaluacion? Evaluacion { get; set; }
    }
}