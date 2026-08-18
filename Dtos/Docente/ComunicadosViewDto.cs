namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class ComunicadosViewDto
    {
        public int SeccionID { get; set; }

        public string GradoSeccion { get; set; } = string.Empty;

        public CrearComunicadoDto NuevoComunicado { get; set; } = new();

        public List<ComunicadoDto> Comunicados { get; set; } = new();
    }
}
