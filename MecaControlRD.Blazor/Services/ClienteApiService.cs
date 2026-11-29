using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class ClientesApiService
    {
        private readonly HttpClient _http;

        public ClientesApiService(HttpClient http)
        {
            _http = http;
        }

        // Obtener todos los clientes
        public async Task<List<ClienteDTO>> ObtenerClientesAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<List<ClienteDTO>>>("api/Clientes");

            return respuesta?.Value ?? new List<ClienteDTO>();
        }

        // Obtener cliente por ID
        public async Task<ClienteDTO?> ObtenerClientePorIdAsync(int id)
        {
            var respuesta = await _http.GetFromJsonAsync<
                RespuestaApi<ClienteDTO>>($"api/Clientes/{id}");

            return respuesta?.Value;
        }

        // Crear cliente
        public async Task<bool> CrearClienteAsync(ClienteDTO cliente)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Clientes", cliente);

            return response.IsSuccessStatusCode;
        }

        // Actualizar cliente
        public async Task<bool> ActualizarClienteAsync(
            ClienteDTO cliente)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Clientes/{cliente.ClienteId}", cliente);

            return response.IsSuccessStatusCode;
        }

        // Eliminar cliente
        public async Task<bool> EliminarClienteAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Clientes/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}