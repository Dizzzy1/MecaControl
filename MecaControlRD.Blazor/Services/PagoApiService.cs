using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class PagoApiService
    {
        private readonly HttpClient _http;

        public PagoApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PagoDTO>> ObtenerPagosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<PagoDTO>>>("api/Pagos");

            return respuesta?.Value ?? new List<PagoDTO>();
        }

        public async Task<bool> CrearPagoAsync(PagoDTO pago)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Pagos", pago);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarPagoAsync(
            int id, PagoDTO pago)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Pagos/{id}", pago);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarPagoAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Pagos/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}