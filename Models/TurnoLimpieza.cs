using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("TurnosLimpieza")]
    public class TurnoLimpieza
    {
        [Key]
        public int TurnoID { get; set; }

        [Required]
        public int SeccionID { get; set; }

        [Required]
        public DateOnly Fecha { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(255)]
        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }

        [ForeignKey(nameof(SeccionID))]
        public Seccion? Seccion { get; set; }

        public ICollection<TurnoLimpiezaDetalle> Detalles { get; set; } = new List<TurnoLimpiezaDetalle>();
    }
}
