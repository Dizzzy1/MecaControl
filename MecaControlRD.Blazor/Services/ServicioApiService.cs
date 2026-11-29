using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class ServicioApiService
    {
        private readonly HttpClient _http;

        public ServicioApiService(HttpClient http)
        {
            _http = http;
        }

        // CONSULTAR SERVICIOS
        public async Task<List<ServicioDTO>> ObtenerServiciosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<ServicioDTO>>>("api/Servicios");

            return respuesta?.Value ?? new List<ServicioDTO>();
        }

        // REGISTRAR SERVICIO
        public async Task<bool> CrearServicioAsync(ServicioDTO servicio)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Servicios", servicio);

            return response.IsSuccessStatusCode;
        }

        // ACTUALIZAR SERVICIO
        public async Task<bool> ActualizarServicioAsync(
            int id, ServicioDTO servicio)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Servicios/{id}", servicio);

            return response.IsSuccessStatusCode;
        }

        // ELIMINAR SERVICIO
        public async Task<bool> EliminarServicioAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Servicios/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}