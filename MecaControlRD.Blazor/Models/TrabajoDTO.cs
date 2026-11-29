namespace MecaControlRD.Blazor.Models
{
    public class TrabajoDTO
    {
        public int TrabajoId { get; set; }
        public int? VehiculoId { get; set; }
        public DateOnly? FechaIngreso { get; set; }
        public DateOnly? FechaSalida { get; set; }
        public string? Descripcion { get; set; }
        public decimal? CostoManoObra { get; set; }
        public decimal? CostoRepuestos { get; set; }
        public decimal? Total { get; set; }
        public string? Estado { get; set; }
        public int? ServiciosId { get; set; }
    }
}