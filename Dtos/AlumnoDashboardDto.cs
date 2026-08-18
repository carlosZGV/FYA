namespace IE_FYA_Blackboard.Dtos
{
    public class AlumnoDashboardDto
    {
        public int AlumnoID { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string DNI { get; set; } = string.Empty;

        public string Grado { get; set; } = string.Empty;

        public string Seccion { get; set; } = string.Empty;

        public List<HorarioAlumnoDto> Horarios { get; set; } = new();

        public List<CursoAlumnoDto> Cursos { get; set; } = new();
    }
}
