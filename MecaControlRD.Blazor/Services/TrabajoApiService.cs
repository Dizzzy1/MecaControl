using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class TrabajoApiService
    {
        private readonly HttpClient _http;

        public TrabajoApiService(HttpClient http)
        {
            _http = http;
        }

        // CONSULTAR TRABAJOS
        public async Task<List<TrabajoDTO>> ObtenerTrabajosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<TrabajoDTO>>>("api/Trabajos");

            return respuesta?.Value ?? new List<TrabajoDTO>();
        }

        // REGISTRAR TRABAJO
        public async Task<bool> CrearTrabajoAsync(TrabajoDTO trabajo)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Trabajos", trabajo);

            return response.IsSuccessStatusCode;
        }

        // ACTUALIZAR TRABAJO
        public async Task<bool> ActualizarTrabajoAsync(
            int id, TrabajoDTO trabajo)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Trabajos/{id}", trabajo);

            return response.IsSuccessStatusCode;
        }

        // ELIMINAR TRABAJO
        public async Task<bool> EliminarTrabajoAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Trabajos/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}