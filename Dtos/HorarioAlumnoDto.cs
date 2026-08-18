namespace IE_FYA_Blackboard.Dtos
{
    public class HorarioAlumnoDto
    {
        public string DiaSemana { get; set; } = string.Empty;

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public string Curso { get; set; } = string.Empty;

        public string Docente { get; set; } = string.Empty;

        public string Aula { get; set; } = string.Empty;

        public bool EsHoy { get; set; }
    }
}