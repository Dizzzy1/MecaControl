using MecaControlRD.Android.Services;
using System.Text.Json;
using System.Net.Http.Json;

namespace MecaControlRD.Android.Pages
{
    public partial class ClientesPage : ContentView
    {
        private readonly ApiService apiService;

        private List<ClienteDto> clientes = new();

        private bool cargando = false;
        private bool datosCargados = false;

        private readonly JsonSerializerOptions opcionesJson = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ClientesPage(ApiService apiService)
        {
            InitializeComponent();

            this.apiService = apiService;

            Loaded += async (s, e) =>
            {
                if (!datosCargados)
                {
                    await CargarClientesAsync();
                }
            };
        }
        // CARGAR CLIENTES DESDE LA API
        private async Task CargarClientesAsync()
        {
            if (cargando)
                return;

            try
            {
                cargando = true;

                var respuesta = await apiService.Http.GetAsync(
                    "api/Clientes");

                respuesta.EnsureSuccessStatusCode();

                var contenido =
                    await respuesta.Content.ReadAsStringAsync();

                var resultado =
                    JsonSerializer.Deserialize<RespuestaApi>(
                        contenido,
                        opcionesJson);

                clientes = resultado?.Value ?? new List<ClienteDto>();

                listaClientes.ItemsSource = clientes;

                datosCargados = true;
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudieron cargar los clientes: " + ex.Message);
            }
            finally
            {
                cargando = false;
            }
        }
        // BUSCADOR DE CLIENTES
        private void txtBuscar_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string busqueda = e.NewTextValue?.Trim() ?? "";

            var resultado = clientes.Where(c =>
                (c.Nombre ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (c.Apellido ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (c.Telefono ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (c.Direccion ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();

            listaClientes.ItemsSource = resultado;
        }
        // MOSTRAR FORMULARIO NUEVO CLIENTE
        private void btnNuevoCliente_Clicked(
            object sender,
            EventArgs e)
        {
            LimpiarFormulario();

            formularioCliente.IsVisible = true;
        }
        // CANCELAR REGISTRO
        private void btnCancelarCliente_Clicked(
            object sender,
            EventArgs e)
        {
            formularioCliente.IsVisible = false;

            LimpiarFormulario();
        }

        // REGISTRAR CLIENTE (POST)
        private async void btnGuardarCliente_Clicked(
            object sender,
            EventArgs e)
        {
            // Validar campos obligatorios.
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                await MostrarAlertaAsync(
                    "Campos obligatorios",
                    "Completa todos los campos antes de guardar.");

                return;
            }

            try
            {
                btnGuardarCliente.IsEnabled = false;

                indicadorRegistro.IsVisible = true;
                indicadorRegistro.IsRunning = true;

                // Crear objeto del cliente.
                var nuevoCliente = new ClienteDto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Fecharegistro = DateOnly.FromDateTime(
                    dpFechaRegistro.Date ?? DateTime.Today)
                };

                // Enviar POST a la API.
                var respuesta = await apiService.Http.PostAsJsonAsync(
                    "api/Clientes",
                    nuevoCliente);

                if (!respuesta.IsSuccessStatusCode)
                {
                    string error =
                        await respuesta.Content.ReadAsStringAsync();

                    await MostrarAlertaAsync(
                        "Error al registrar",
                        $"La API respondió con HTTP {(int)respuesta.StatusCode}.\n{error}");

                    return;
                }

                // Limpiar formulario y cerrar.
                formularioCliente.IsVisible = false;

                LimpiarFormulario();

                // Limpiar buscador.
                txtBuscar.Text = string.Empty;

                // Actualizar listado.
                await CargarClientesAsync();

                await MostrarAlertaAsync(
                    "Registro exitoso",
                    "El cliente se ha registrado correctamente.");
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudo registrar el cliente: " + ex.Message);
            }
            finally
            {
                btnGuardarCliente.IsEnabled = true;

                indicadorRegistro.IsRunning = false;
                indicadorRegistro.IsVisible = false;
            }
        }
        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtDireccion.Text = string.Empty;

            dpFechaRegistro.Date = DateTime.Today;
        }
        // MOSTRAR MENSAJES
        private async Task MostrarAlertaAsync(
            string titulo,
            string mensaje)
        {
            var pagina = Application.Current?
                .Windows.FirstOrDefault()?.Page;

            if (pagina != null)
            {
                await pagina.DisplayAlert(
                    titulo,
                    mensaje,
                    "Aceptar");
            }
        }
    }
    // RESPUESTA DE LA API
    public class RespuestaApi
    {
        public List<ClienteDto>? Value { get; set; }
    }
    // MODELO DE CLIENTE
    public class ClienteDto
    {
        public int ClienteId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateOnly? Fecharegistro { get; set; }

        public string NombreCompleto =>
            $"{Nombre} {Apellido}".Trim();
    }
}
