namespace IE_FYA_Blackboard.Dtos
{
    public class HorarioListarDto
    {
        public int HorarioID { get; set; }
        public string DiaSemana { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string NombreCurso { get; set; } = string.Empty;
        public string NombreDocente { get; set; } = string.Empty;
        public string CodigoAula { get; set; } = string.Empty;
        public string NombreSeccion { get; set; } = string.Empty;
        public string NombreGrado { get; set; } = string.Empty;
    }
}
