namespace MecaControlRD.Blazor.Models
{
    public class VehiculoDTO
    {
        public int VehiculoId { get; set; }
        public int? ClienteId { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int? Anio { get; set; }
        public string? Placa { get; set; }
        public string? Color { get; set; }
    }
}