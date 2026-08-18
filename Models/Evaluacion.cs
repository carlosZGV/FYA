using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Evaluaciones")]
    public class Evaluacion
    {
        [Key]
        public int EvaluacionID { get; set; }

        [Required]
        public int AsignacionID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(30)]
        public string Tipo { get; set; }

        [Required]
        [Range(1, 4)]
        public int Bimestre { get; set; }

        [Required]
        [Range(0.01, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Peso { get; set; }

        public DateOnly? Fecha { get; set; }

        [ForeignKey(nameof(AsignacionID))]
        public AsignacionDocente? AsignacionDocente { get; set; }

        public ICollection<Notas> Notas { get; set; } = new List<Notas>();
    }
}
