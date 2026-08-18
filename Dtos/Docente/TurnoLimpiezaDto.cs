namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class TurnoLimpiezaDto
    {
        public int TurnoID { get; set; }

        public DateOnly Fecha { get; set; }

        public string Estado { get; set; } = string.Empty;

        public string? Observacion { get; set; }

        public List<string> Alumnos { get; set; } = new();
    }
}
