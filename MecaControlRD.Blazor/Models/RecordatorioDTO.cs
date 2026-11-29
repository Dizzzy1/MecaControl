namespace MecaControlRD.Blazor.Models
{
    public class RecordatorioDTO
    {
        public int RecordatorioId { get; set; }
        public int? TrabajoId { get; set; }
        public DateOnly? FechaEnvio { get; set; }
    }
}
