namespace MecaControlRD.Blazor.Models
{
    public class PagoDTO
    {
        public int PagoId { get; set; }
        public int? TrabajoId { get; set; }
        public DateOnly? FechaPago { get; set; }
        public decimal? Monto { get; set; }
    }
}
