
using MecaControlRD.Android.Services;
using System.Text.Json;

namespace MecaControlRD.Android
{
    public partial class MainPage : ContentPage
    {
        private readonly ApiService apiService;

        private bool datosCargados = false;
        private bool cargando = false;

        public MainPage(ApiService apiService)
        {
            InitializeComponent();

            this.apiService = apiService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CargarDashboardDesdeShellAsync();
        }

        public async Task CargarDashboardDesdeShellAsync()
        {
            if (datosCargados || cargando)
                return;

            await CargarDashboardAsync();
        }

        private async Task CargarDashboardAsync()
        {
            try
            {
                cargando = true;

                IndicadorCarga.IsVisible = true;
                IndicadorCarga.IsRunning = true;

                lblEstado.Text = "Consultando información...";

                int clientes = await ObtenerCantidadAsync(
                    "api/Clientes");

                int vehiculos = await ObtenerCantidadAsync(
                    "api/Vehiculos");

                int trabajos = await ObtenerCantidadAsync(
                    "api/Trabajos");

                int pagos = await ObtenerCantidadAsync(
                    "api/Pagos");

                lblTotalClientes.Text = clientes.ToString();
                lblTotalVehiculos.Text = vehiculos.ToString();
                lblTotalTrabajos.Text = trabajos.ToString();
                lblTotalPagos.Text = pagos.ToString();

                datosCargados = true;

                lblEstado.Text =
                    "Información actualizada correctamente";
            }
            catch (Exception ex)
            {
                lblEstado.Text =
                    "Error al cargar información: " + ex.Message;
            }
            finally
            {
                cargando = false;

                IndicadorCarga.IsRunning = false;
                IndicadorCarga.IsVisible = false;
            }
        }

        private async Task<int> ObtenerCantidadAsync(
            string endpoint)
        {
            var respuesta = await apiService.Http.GetAsync(endpoint);

            respuesta.EnsureSuccessStatusCode();

            var contenido =
                await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            return documento.RootElement
                .GetProperty("value")
                .GetArrayLength();
        }
    }
}
