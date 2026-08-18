namespace IE_FYA_Blackboard.Dtos.Docente
{
    public class ComunicadoDto
    {
        public int ComunicadoID { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Contenido { get; set; } = string.Empty;

        public bool EsImportante { get; set; }

        public DateTime FechaPublicacion { get; set; }

        public DateTime? FechaExpiracion { get; set; }

        public bool Activo { get; set; }
    }
}
