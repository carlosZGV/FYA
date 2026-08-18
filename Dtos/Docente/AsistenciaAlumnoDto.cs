namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class AsistenciaAlumnoDto
    {
        public int AlumnoID { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Estado { get; set; } = "Presente";
        public string? Observacion { get; set; }

    }
}
