using System.Net.Http.Json;
using MecaControlRD.Blazor.Models;

namespace MecaControlRD.Blazor.Services
{
    public class UsuarioApiService
    {
        private readonly HttpClient _http;

        public UsuarioApiService(HttpClient http)
        {
            _http = http;
        }

        // CONSULTAR USUARIOS
        public async Task<List<UsuarioDTO>> ObtenerUsuariosAsync()
        {
            var respuesta = await _http.GetFromJsonAsync<List<UsuarioDTO>>(
                "api/Usuarios");

            return respuesta ?? new List<UsuarioDTO>();
        }

        // REGISTRAR USUARIO
        public async Task<bool> CrearUsuarioAsync(UsuarioDTO usuario)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Usuarios", usuario);

            return response.IsSuccessStatusCode;
        }

        // ACTUALIZAR USUARIO
        public async Task<bool> ActualizarUsuarioAsync(
            int id, UsuarioDTO usuario)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/Usuarios/{id}", usuario);

            return response.IsSuccessStatusCode;
        }

        // ELIMINAR USUARIO
        public async Task<bool> EliminarUsuarioAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Usuarios/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}