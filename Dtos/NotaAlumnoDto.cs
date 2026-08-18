namespace IE_FYA_Blackboard.Dtos
{
    public class NotaAlumnoDto
    {
        public int NotaID { get; set; }

        public string Curso { get; set; } = string.Empty;

        public int Bimestre { get; set; }

        public decimal NotaEvaluacion { get; set; }

        public string? Observacion { get; set; }
    }
}
