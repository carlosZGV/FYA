namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class EvaluacionesViewDto
    {
        public int AsignacionID { get; set; }

        public string CursoNombre { get; set; } = string.Empty;
        public string GradoSeccion { get; set; } = string.Empty;

        public CrearEvaluacionDto NuevaEvaluacion { get; set; } = new();

        public List<EvaluacionDto> Evaluaciones { get; set; } = new();
    }
}
