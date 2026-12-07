
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private DataGridView dgvActividadReciente;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }

        // Modelo para las actividades recientes
        private class ActividadDTO
        {
            public string Tipo { get; set; } = "";
            public string Descripcion { get; set; } = "";
            public DateTime Fecha { get; set; }
            public decimal Monto { get; set; }
        }

        // Respuesta general de la API
        private class ListaResponse<T>
        {
            public List<T> Value { get; set; } = new();
        }

        // DTO de trabajos
        private class TrabajoDTO
        {
            public int TrabajoId { get; set; }
            public string? Descripcion { get; set; }
            public DateOnly? FechaIngreso { get; set; }
            public decimal? Total { get; set; }
        }

        // DTO de pagos
        private class PagoDTO
        {
            public int PagoId { get; set; }
            public int? TrabajoId { get; set; }
            public DateOnly? FechaPago { get; set; }
            public decimal? Monto { get; set; }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await CargarDashboard();
        }

        // Cargar toda la información del dashboard
        private async Task CargarDashboard()
        {
            await CargarIndicadores();
            await CargarActividadesRecientes();
        }

        // Cargar cantidades de cada categoría
        private async Task CargarIndicadores()
        {
            try
            {
                var clientes = await httpClient.GetFromJsonAsync<ListaResponse<JsonElement>>(
                    "api/Clientes", jsonOptions);

                var vehiculos = await httpClient.GetFromJsonAsync<ListaResponse<JsonElement>>(
                    "api/Vehiculos", jsonOptions);

                var trabajos = await httpClient.GetFromJsonAsync<ListaResponse<JsonElement>>(
                    "api/Trabajos", jsonOptions);

                var pagos = await httpClient.GetFromJsonAsync<ListaResponse<JsonElement>>(
                    "api/Pagos", jsonOptions);

                lblTotalClientes.Text =
                    clientes?.Value.Count.ToString() ?? "0";

                lblTotalVehiculos.Text =
                    vehiculos?.Value.Count.ToString() ?? "0";

                lblTotalTrabajos.Text =
                    trabajos?.Value.Count.ToString() ?? "0";

                lblTotalPagos.Text =
                    pagos?.Value.Count.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los indicadores.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Cargar trabajos y pagos recientes
        private async Task CargarActividadesRecientes()
        {
            try
            {
                var trabajos = await httpClient.GetFromJsonAsync<ListaResponse<TrabajoDTO>>(
                    "api/Trabajos", jsonOptions);

                var pagos = await httpClient.GetFromJsonAsync<ListaResponse<PagoDTO>>(
                    "api/Pagos", jsonOptions);

                List<ActividadDTO> actividades = new();

                // Agregar trabajos
                if (trabajos?.Value != null)
                {
                    foreach (var trabajo in trabajos.Value)
                    {
                        actividades.Add(new ActividadDTO
                        {
                            Tipo = "Trabajo",
                            Descripcion = trabajo.Descripcion ?? "Trabajo registrado",
                            Fecha = trabajo.FechaIngreso?.ToDateTime(TimeOnly.MinValue)
                                ?? DateTime.MinValue,
                            Monto = trabajo.Total ?? 0
                        });
                    }
                }

                // Agregar pagos
                if (pagos?.Value != null)
                {
                    foreach (var pago in pagos.Value)
                    {
                        actividades.Add(new ActividadDTO
                        {
                            Tipo = "Pago",
                            Descripcion = "Pago del trabajo #" + pago.TrabajoId,
                            Fecha = pago.FechaPago?.ToDateTime(TimeOnly.MinValue)
                                ?? DateTime.MinValue,
                            Monto = pago.Monto ?? 0
                        });
                    }
                }

                // Ordenar desde el más reciente
                actividades = actividades
                    .Where(a => a.Fecha != DateTime.MinValue)
                    .OrderByDescending(a => a.Fecha)
                    .Take(10)
                    .ToList();

                MostrarActividades(actividades);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las actividades recientes.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Crear la tabla de actividades dentro del panel
        private void MostrarActividades(List<ActividadDTO> actividades)
        {
            pnlActividadReciente.Controls.Clear();

            dgvActividadReciente = new DataGridView();

            dgvActividadReciente.Dock = DockStyle.Fill;
            dgvActividadReciente.ReadOnly = true;
            dgvActividadReciente.AllowUserToAddRows = false;
            dgvActividadReciente.AllowUserToDeleteRows = false;
            dgvActividadReciente.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvActividadReciente.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvActividadReciente.MultiSelect = false;
            dgvActividadReciente.RowHeadersVisible = false;
            dgvActividadReciente.BackgroundColor = Color.White;
            dgvActividadReciente.BorderStyle = BorderStyle.None;

            dgvActividadReciente.Columns.Add("Tipo", "Actividad");
            dgvActividadReciente.Columns.Add("Descripcion", "Descripción");
            dgvActividadReciente.Columns.Add("Fecha", "Fecha");
            dgvActividadReciente.Columns.Add("Monto", "Monto");

            dgvActividadReciente.Columns["Tipo"]!.FillWeight = 65;
            dgvActividadReciente.Columns["Descripcion"]!.FillWeight = 160;
            dgvActividadReciente.Columns["Fecha"]!.FillWeight = 90;
            dgvActividadReciente.Columns["Monto"]!.FillWeight = 90;

            foreach (var actividad in actividades)
            {
                dgvActividadReciente.Rows.Add(
                    actividad.Tipo,
                    actividad.Descripcion,
                    actividad.Fecha.ToString("dd/MM/yyyy"),
                    actividad.Monto.ToString("N2")
                );
            }

            pnlActividadReciente.Controls.Add(dgvActividadReciente);
        }

        // Mostrar el inicio
        private async void btnInicio1_Click(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = true;
            pnlCardVehiculos.Visible = true;
            pnlCardTrabajos.Visible = true;
            pnlCardPagos.Visible = true;

            lblTitulo.Text = "Panel principal";

            await CargarDashboard();
        }

        // Abrir formulario de clientes
        private void btnClientes_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario(new FormClientes());

            lblTitulo.Text = "Gestión de Clientes";
        }

        // Abrir formulario de vehículos
        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormVehiculos());

            lblTitulo.Text = "Gestión de Vehículos";
        }

        // Abrir formulario de pagos
        private void btnPagos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormPagos());

            lblTitulo.Text = "Gestión de Pagos";
        }

        // Abrir formulario de trabajos
        private void btnTrabajos_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario(new FormTrabajos());

            lblTitulo.Text = "Gestión de Trabajos";
        }

        // Abrir formulario de servicios
        private void btnServicios_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario(new FormServicios());

            lblTitulo.Text = "Gestión de Servicios";
        }

        // Abrir formulario de recordatorios
        private void btnRecordatorios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormRecordatorios());

            lblTitulo.Text = "Gestión de Recordatorios";
        }

        // Método general para abrir formularios dentro del panel
        private void AbrirFormulario(Form formulario)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();
        }

        // Eventos vacíos conservados por compatibilidad con el diseñador
        private void btnTrabajos_Click(object sender, EventArgs e)
        {
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
        }

        private void pnlContenido_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
