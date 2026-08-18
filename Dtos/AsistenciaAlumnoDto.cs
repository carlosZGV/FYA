namespace IE_FYA_Blackboard.Dtos
{
    public class AsistenciaAlumnoDto
    {
        public DateTime Fecha { get; set; }

        public string Curso { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public string? Observacion { get; set; }
    }
}
