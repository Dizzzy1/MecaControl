
using MecaControlRD.Android.Services;
using System.Text.Json;
using System.Net.Http.Json;

namespace MecaControlRD.Android.Pages
{
    public partial class VehiculosPage : ContentView
    {
        private readonly ApiService apiService;

        private List<VehiculoDto> vehiculos = new();
        private List<ClienteDto> clientes = new();

        private bool cargando = false;
        private bool datosCargados = false;

        private readonly JsonSerializerOptions opcionesJson = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public VehiculosPage(ApiService apiService)
        {
            InitializeComponent();

            this.apiService = apiService;

            Loaded += async (s, e) =>
            {
                if (!datosCargados)
                    await CargarDatosAsync();
            };
        }

        // CARGAR CLIENTES Y VEHICULOS
        private async Task CargarDatosAsync()
        {
            if (cargando)
                return;

            try
            {
                cargando = true;

                await CargarClientesAsync();
                await CargarVehiculosAsync();

                datosCargados = true;
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudieron cargar los datos: " + ex.Message);
            }
            finally
            {
                cargando = false;
            }
        }

        // CONSULTAR CLIENTES
        private async Task CargarClientesAsync()
        {
            var respuesta = await apiService.Http.GetAsync("api/Clientes");

            respuesta.EnsureSuccessStatusCode();

            var contenido = await respuesta.Content.ReadAsStringAsync();

            var resultado = JsonSerializer.Deserialize<RespuestaApi<ClienteDto>>(
                contenido, opcionesJson);

            clientes = resultado?.Value ?? new List<ClienteDto>();

            pickerCliente.ItemsSource = clientes;
        }

        // CONSULTAR VEHICULOS
        private async Task CargarVehiculosAsync()
        {
            var respuesta = await apiService.Http.GetAsync("api/Vehiculos");

            respuesta.EnsureSuccessStatusCode();

            var contenido = await respuesta.Content.ReadAsStringAsync();

            var resultado = JsonSerializer.Deserialize<RespuestaApi<VehiculoDto>>(
                contenido, opcionesJson);

            vehiculos = resultado?.Value ?? new List<VehiculoDto>();

            AplicarBusqueda(txtBuscar.Text);
        }

        // BUSCADOR
        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarBusqueda(e.NewTextValue);
        }

        private void AplicarBusqueda(string? busqueda)
        {
            busqueda = busqueda?.Trim() ?? "";

            var resultado = vehiculos.Where(v =>
                (v.Placa ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                (v.Marca ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                (v.Modelo ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            listaVehiculos.ItemsSource = resultado;
        }

        // MOSTRAR FORMULARIO
        private async void btnNuevoVehiculo_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (clientes.Count == 0)
                {
                    await MostrarAlertaAsync(
                        "Sin clientes",
                        "Primero debes registrar al menos un cliente.");
                    return;
                }

                await CargarClientesAsync();

                pickerCliente.SelectedItem = null;

                LimpiarFormulario();

                formularioVehiculo.IsVisible = true;
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudieron cargar los clientes: " + ex.Message);
            }
        }

        // CANCELAR
        private void btnCancelarVehiculo_Clicked(object sender, EventArgs e)
        {
            formularioVehiculo.IsVisible = false;
            LimpiarFormulario();
        }

        // REGISTRAR VEHICULO
        private async void btnGuardarVehiculo_Clicked(object sender, EventArgs e)
        {
            if (pickerCliente.SelectedItem is not ClienteDto clienteSeleccionado)
            {
                await MostrarAlertaAsync(
                    "Cliente requerido",
                    "Selecciona el cliente propietario del vehículo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text))
            {
                await MostrarAlertaAsync(
                    "Campos obligatorios",
                    "Completa la marca, modelo, placa y color.");
                return;
            }

            int? anio = null;

            if (!string.IsNullOrWhiteSpace(txtAnio.Text))
            {
                if (!int.TryParse(txtAnio.Text.Trim(), out int anioIngresado) ||
                    anioIngresado < 1886 ||
                    anioIngresado > DateTime.Today.Year + 1)
                {
                    await MostrarAlertaAsync(
                        "Año inválido",
                        "Introduce un año válido.");
                    return;
                }

                anio = anioIngresado;
            }

            try
            {
                btnGuardarVehiculo.IsEnabled = false;
                indicadorRegistro.IsVisible = true;
                indicadorRegistro.IsRunning = true;

                var nuevoVehiculo = new
                {
                    ClienteId = clienteSeleccionado.ClienteId,
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    Anio = anio,
                    Placa = txtPlaca.Text.Trim(),
                    Color = txtColor.Text.Trim()
                };

                var respuesta = await apiService.Http.PostAsJsonAsync(
                    "api/Vehiculos", nuevoVehiculo);

                if (!respuesta.IsSuccessStatusCode)
                {
                    string error = await respuesta.Content.ReadAsStringAsync();

                    await MostrarAlertaAsync(
                        "Error al registrar",
                        $"La API respondió con HTTP {(int)respuesta.StatusCode}.\n{error}");

                    return;
                }

                formularioVehiculo.IsVisible = false;

                LimpiarFormulario();
                txtBuscar.Text = string.Empty;

                await CargarVehiculosAsync();

                await MostrarAlertaAsync(
                    "Registro exitoso",
                    "El vehículo se ha registrado correctamente.");
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudo registrar el vehículo: " + ex.Message);
            }
            finally
            {
                btnGuardarVehiculo.IsEnabled = true;
                indicadorRegistro.IsRunning = false;
                indicadorRegistro.IsVisible = false;
            }
        }

        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            pickerCliente.SelectedItem = null;

            txtMarca.Text = string.Empty;
            txtModelo.Text = string.Empty;
            txtAnio.Text = string.Empty;
            txtPlaca.Text = string.Empty;
            txtColor.Text = string.Empty;
        }

        // MOSTRAR ALERTAS
        private async Task MostrarAlertaAsync(string titulo, string mensaje)
        {
            var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (pagina != null)
                await pagina.DisplayAlert(titulo, mensaje, "Aceptar");
        }
    }

    // RESPUESTA GENERICA DE LA API
    public class RespuestaApi<T>
    {
        public List<T>? Value { get; set; }
    }

    // DTO VEHICULO
    public class VehiculoDto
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
