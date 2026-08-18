namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class AnotacionDto
    {
        public int AnotacionID { get; set; }

        public DateOnly Fecha { get; set; }

        public string Alumno { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string Gravedad { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string? MedidaTomada { get; set; }
    }
}
