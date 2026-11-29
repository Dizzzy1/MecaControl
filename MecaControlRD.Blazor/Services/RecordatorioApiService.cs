using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class RecordatorioApiService
    {
        private readonly HttpClient _http;

        public RecordatorioApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RecordatorioDTO>> ObtenerRecordatoriosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<RecordatorioDTO>>>("api/Recordatorios");

            return respuesta?.Value ?? new List<RecordatorioDTO>();
        }

        public async Task<bool> CrearRecordatorioAsync(
            RecordatorioDTO recordatorio)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Recordatorios", recordatorio);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarRecordatorioAsync(
            int id, RecordatorioDTO recordatorio)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Recordatorios/{id}", recordatorio);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarRecordatorioAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Recordatorios/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}