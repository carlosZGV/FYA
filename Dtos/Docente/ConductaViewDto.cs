namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class ConductaViewDto
    {
        public int AsignacionID { get; set; }

        public string CursoNombre { get; set; } = string.Empty;

        public string GradoSeccion { get; set; } = string.Empty;

        public List<AlumnoLimpiezaDto> Alumnos { get; set; } = new();

        public CrearAnotacionDto NuevaAnotacion { get; set; } = new();

        public List<AnotacionDto> Anotaciones { get; set; } = new();
    }
}
