using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class VehiculosApiService
    {
        private readonly HttpClient _http;

        public VehiculosApiService(HttpClient http)
        {
            _http = http;
        }

        // Obtener todos los vehículos
        public async Task<List<VehiculoDTO>> ObtenerVehiculosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<VehiculoDTO>>>("api/Vehiculos");

            return respuesta?.Value ?? new List<VehiculoDTO>();
        }

        // Buscar vehículo por ID
        public async Task<VehiculoDTO?> ObtenerVehiculoPorIdAsync(int id)
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<VehiculoDTO>>($"api/Vehiculos/{id}");

            return respuesta?.Value;
        }

        // Registrar vehículo
        public async Task<bool> CrearVehiculoAsync(VehiculoDTO vehiculo)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Vehiculos", vehiculo);

            return response.IsSuccessStatusCode;
        }

        // Actualizar vehículo
        public async Task<bool> ActualizarVehiculoAsync(VehiculoDTO vehiculo)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Vehiculos/{vehiculo.VehiculoId}", vehiculo);

            return response.IsSuccessStatusCode;
        }

        // Eliminar vehículo
        public async Task<bool> EliminarVehiculoAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Vehiculos/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}