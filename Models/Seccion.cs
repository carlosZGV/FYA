using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Secciones")]
    public class Seccion
    {
        [Key]
        public int SeccionID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int GradoID { get; set; }

        [ForeignKey("GradoID")]
        public Grado? Grado { get; set; }
    }
}
