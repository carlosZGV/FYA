namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class RegistroNotasViewDto
    {
        public int EvaluacionID { get; set; }

        public int AsignacionID { get; set; }

        public string CursoNombre { get; set; } = string.Empty;

        public string GradoSeccion { get; set; } = string.Empty;

        public string EvaluacionNombre { get; set; } = string.Empty;

        public string TipoEvaluacion { get; set; } = string.Empty;

        public int Bimestre { get; set; }

        public decimal Peso { get; set; }

        public List<NotaAlumnoDto> Alumnos { get; set; } = new();
    }
}
