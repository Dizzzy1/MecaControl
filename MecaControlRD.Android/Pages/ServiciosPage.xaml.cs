
using MecaControlRD.Android.Services;
using System.Text.Json;
using System.Net.Http.Json;
using System.Globalization;

namespace MecaControlRD.Android.Pages
{
    public partial class ServiciosPage : ContentView
    {
        private readonly ApiService apiService;

        private List<ServicioDto> servicios = new();

        private bool cargando = false;
        private bool datosCargados = false;

        private readonly JsonSerializerOptions opcionesJson = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ServiciosPage(ApiService apiService)
        {
            InitializeComponent();

            this.apiService = apiService;

            Loaded += async (s, e) =>
            {
                if (!datosCargados)
                    await CargarServiciosAsync();
            };
        }

        // CONSULTAR SERVICIOS
        private async Task CargarServiciosAsync()
        {
            if (cargando)
                return;

            try
            {
                cargando = true;

                var respuesta = await apiService.Http.GetAsync("api/Servicios");

                respuesta.EnsureSuccessStatusCode();

                var contenido = await respuesta.Content.ReadAsStringAsync();

                var resultado = JsonSerializer.Deserialize<RespuestaApiServicios<ServicioDto>>(
                contenido, opcionesJson);

                servicios = resultado?.Value ?? new List<ServicioDto>();

                AplicarBusqueda(txtBuscar.Text);

                datosCargados = true;
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudieron cargar los servicios: " + ex.Message);
            }
            finally
            {
                cargando = false;
            }
        }

        // BUSCADOR
        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarBusqueda(e.NewTextValue);
        }

        private void AplicarBusqueda(string? busqueda)
        {
            busqueda = busqueda?.Trim() ?? "";

            var resultado = servicios.Where(s =>
                (s.NombreServicio ?? "").Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            listaServicios.ItemsSource = resultado;
        }

        // MOSTRAR FORMULARIO
        private void btnNuevoServicio_Clicked(object sender, EventArgs e)
        {
            LimpiarFormulario();

            formularioServicio.IsVisible = true;
        }

        // CANCELAR REGISTRO
        private void btnCancelarServicio_Clicked(object sender, EventArgs e)
        {
            formularioServicio.IsVisible = false;

            LimpiarFormulario();
        }

        // GUARDAR SERVICIO
        private async void btnGuardarServicio_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreServicio.Text))
            {
                await MostrarAlertaAsync(
                    "Campo obligatorio",
                    "Introduce el nombre del servicio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrecioBase.Text))
            {
                await MostrarAlertaAsync(
                    "Campo obligatorio",
                    "Introduce el precio base del servicio.");
                return;
            }

            string precioTexto = txtPrecioBase.Text.Trim();

            if (!decimal.TryParse(
                    precioTexto,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal precio))
            {
                if (!decimal.TryParse(
                        precioTexto,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out precio))
                {
                    await MostrarAlertaAsync(
                        "Precio inválido",
                        "Introduce un precio válido.");
                    return;
                }
            }

            if (precio < 0)
            {
                await MostrarAlertaAsync(
                    "Precio inválido",
                    "El precio no puede ser negativo.");
                return;
            }

            try
            {
                btnGuardarServicio.IsEnabled = false;

                indicadorRegistro.IsVisible = true;
                indicadorRegistro.IsRunning = true;

                var nuevoServicio = new
                {
                    NombreServicio = txtNombreServicio.Text.Trim(),
                    PrecioBase = precio,
                    TiempoEstimado = string.IsNullOrWhiteSpace(txtTiempoEstimado.Text)
                        ? null
                        : txtTiempoEstimado.Text.Trim()
                };

                var respuesta = await apiService.Http.PostAsJsonAsync(
                    "api/Servicios", nuevoServicio);

                if (!respuesta.IsSuccessStatusCode)
                {
                    string error = await respuesta.Content.ReadAsStringAsync();

                    await MostrarAlertaAsync(
                        "Error al registrar",
                        $"La API respondió con HTTP {(int)respuesta.StatusCode}.\n{error}");

                    return;
                }

                formularioServicio.IsVisible = false;

                LimpiarFormulario();

                txtBuscar.Text = string.Empty;

                datosCargados = false;

                await CargarServiciosAsync();

                await MostrarAlertaAsync(
                    "Registro exitoso",
                    "El servicio se ha registrado correctamente.");
            }
            catch (Exception ex)
            {
                await MostrarAlertaAsync(
                    "Error",
                    "No se pudo registrar el servicio: " + ex.Message);
            }
            finally
            {
                btnGuardarServicio.IsEnabled = true;

                indicadorRegistro.IsRunning = false;
                indicadorRegistro.IsVisible = false;
            }
        }

        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            txtNombreServicio.Text = string.Empty;
            txtPrecioBase.Text = string.Empty;
            txtTiempoEstimado.Text = string.Empty;
        }

        // MOSTRAR ALERTAS
        private async Task MostrarAlertaAsync(string titulo, string mensaje)
        {
            var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (pagina != null)
                await pagina.DisplayAlert(titulo, mensaje, "Aceptar");
        }
    }

    // RESPUESTA DE LA API
    public class RespuestaApiServicios<T>
    {
        public List<T>? Value { get; set; }
    }

    // DTO DE SERVICIOS
    public class ServicioDto
    {
        public int ServiciosId { get; set; }
        public string? NombreServicio { get; set; }
        public decimal? PrecioBase { get; set; }
        public string? TiempoEstimado { get; set; }
    }
}
