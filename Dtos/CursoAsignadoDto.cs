namespace IE_FYA_Blackboard.Dtos
{
    public class CursoAsignadoDto
    {
        public int AsignacionID { get; set; }

        public int CursoID { get; set; }

        public string CursoNombre { get; set; } = string.Empty;

        public int SeccionID { get; set; }

        public string SeccionNombre { get; set; } = string.Empty;

        public string GradoNombre { get; set; } = string.Empty;

        public int CantidadAlumnos { get; set; }

        public string Horario { get; set; } = string.Empty;

        public string Aula { get; set; } = string.Empty;
    }
}