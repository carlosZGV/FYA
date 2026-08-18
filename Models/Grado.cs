using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IE_FYA_Blackboard.Models
{
    [Table("Grados")]
    public class Grado
    {
        [Key]
        public int GradoID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Seccion> Secciones { get; set; } = new List<Seccion>();
    }
}
