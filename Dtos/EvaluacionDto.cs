namespace IE_FYA_Blackboard.Dtos
{
    public class EvaluacionDto
    {
        public int EvaluacionID { get; set; }
        public int AsignacionID { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;

        public int Bimestre { get; set; }
        public decimal Peso { get; set; }
        public DateOnly? Fecha { get; set; }

        public int CantidadNotasRegistradas { get; set; }
    }
}
