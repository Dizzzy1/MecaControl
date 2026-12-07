using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormTrabajos : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private int? trabajoSeleccionadoId = null;
        private TrabajoDTO? trabajoSeleccionado = null;
        private bool procesandoTrabajo = false;

        // DTO de Trabajo
        public class TrabajoDTO
        {
            public int TrabajoId { get; set; }
            public int? VehiculoId { get; set; }
            public DateOnly? FechaIngreso { get; set; }
            public DateOnly? FechaSalida { get; set; }
            public string? Descripcion { get; set; }
            public decimal? CostoManoObra { get; set; }
            public decimal? CostoRepuestos { get; set; }
            public decimal? Total { get; set; }
            public string? Estado { get; set; }
            public int? ServiciosId { get; set; }
        }

        // DTO de Vehículos
        public class VehiculoDTO
        {
            public int VehiculoId { get; set; }
            public int? ClienteId { get; set; }
            public string? Marca { get; set; }
            public string? Modelo { get; set; }
            public int? Anio { get; set; }
            public string? Placa { get; set; }
            public string? Color { get; set; }

            public string Descripcion =>
                $"{Marca} {Modelo} - {Placa}";
        }

        // DTO de Servicios
        public class ServicioDTO
        {
            public int ServiciosId { get; set; }
            public string? NombreServicio { get; set; }
            public decimal? PrecioBase { get; set; }
            public string? TiempoEstimado { get; set; }
        }

        // Respuestas de la API
        public class TrabajosResponse
        {
            public List<TrabajoDTO> Value { get; set; } = new();
        }

        public class VehiculosResponse
        {
            public List<VehiculoDTO> Value { get; set; } = new();
        }

        public class ServiciosResponse
        {
            public List<ServicioDTO> Value { get; set; } = new();
        }

        public FormTrabajos()
        {
            InitializeComponent();

            Load += FormTrabajos_Load;

            dgvTrabajos.CellClick += dgvTrabajos_CellClick;

            btnRegistrarTrabajo.Click += btnRegistrarTrabajo_Click;
            btnEditarTrabajo.Click += btnEditarTrabajo_Click;
            btnEliminarTrabajo.Click += btnEliminarTrabajo_Click;
            btnLimpiar5.Click += btnLimpiar_Click;

            txtCostoManoObra.TextChanged += CalcularTotal;
            txtCostoRepuestos.TextChanged += CalcularTotal;

            dtpFechaIngreso.ShowCheckBox = true;
            dtpFechaSalida.ShowCheckBox = true;

            dtpFechaIngreso.Checked = true;
            dtpFechaSalida.Checked = false;

            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbEstado.Items.AddRange(new object[]
            {
                "Pendiente",
                "En proceso",
                "Completado",
                "Pagado"
            });
        }

        private async void FormTrabajos_Load(object sender, EventArgs e)
        {
            await CargarVehiculos();
            await CargarServicios();
            await CargarTrabajos();
        }

        // CARGAR VEHÍCULOS
        private async Task CargarVehiculos()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Vehiculos");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<VehiculosResponse>(jsonOptions);

                cmbVehiculo.DataSource = resultado?.Value;

                cmbVehiculo.DisplayMember = nameof(VehiculoDTO.Descripcion);
                cmbVehiculo.ValueMember = nameof(VehiculoDTO.VehiculoId);

                cmbVehiculo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los vehículos.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CARGAR SERVICIOS
        private async Task CargarServicios()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Servicios");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<ServiciosResponse>(jsonOptions);

                cmbServicio.DataSource = resultado?.Value;

                cmbServicio.DisplayMember = nameof(ServicioDTO.NombreServicio);
                cmbServicio.ValueMember = nameof(ServicioDTO.ServiciosId);

                cmbServicio.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los servicios.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CARGAR TRABAJOS
        private async Task CargarTrabajos()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Trabajos");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<TrabajosResponse>(jsonOptions);

                dgvTrabajos.DataSource = resultado?.Value;

                dgvTrabajos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los trabajos.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECCIONAR TRABAJO
        private void dgvTrabajos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTrabajos.Rows[e.RowIndex].DataBoundItem is TrabajoDTO trabajo)
            {
                trabajoSeleccionado = trabajo;
            }
        }

        // PREPARAR EDICIÓN
        private void btnEditarTrabajo_Click(object sender, EventArgs e)
        {
            if (trabajoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un trabajo para editar.");
                return;
            }

            trabajoSeleccionadoId = trabajoSeleccionado.TrabajoId;

            cmbVehiculo.SelectedValue = trabajoSeleccionado.VehiculoId;
            cmbServicio.SelectedValue = trabajoSeleccionado.ServiciosId;

            dtpFechaIngreso.Checked = trabajoSeleccionado.FechaIngreso.HasValue;

            if (trabajoSeleccionado.FechaIngreso.HasValue)
            {
                dtpFechaIngreso.Value =
                    trabajoSeleccionado.FechaIngreso.Value.ToDateTime(TimeOnly.MinValue);
            }

            dtpFechaSalida.Checked = trabajoSeleccionado.FechaSalida.HasValue;

            if (trabajoSeleccionado.FechaSalida.HasValue)
            {
                dtpFechaSalida.Value =
                    trabajoSeleccionado.FechaSalida.Value.ToDateTime(TimeOnly.MinValue);
            }

            txtDescripcion.Text = trabajoSeleccionado.Descripcion ?? "";

            txtCostoManoObra.Text =
                trabajoSeleccionado.CostoManoObra?.ToString() ?? "";

            txtCostoRepuestos.Text =
                trabajoSeleccionado.CostoRepuestos?.ToString() ?? "";

            txtTotal.Text = trabajoSeleccionado.Total?.ToString() ?? "";

            cmbEstado.SelectedItem = trabajoSeleccionado.Estado;

            btnRegistrarTrabajo.Text = "Confirmar";
        }

        // REGISTRAR O CONFIRMAR EDICIÓN
        private async void btnRegistrarTrabajo_Click(object sender, EventArgs e)
        {
            if (procesandoTrabajo)
                return;

            procesandoTrabajo = true;
            btnRegistrarTrabajo.Enabled = false;

            try
            {
                if (trabajoSeleccionadoId != null)
                    await EditarTrabajo();
                else
                    await RegistrarTrabajo();
            }
            finally
            {
                procesandoTrabajo = false;
                btnRegistrarTrabajo.Enabled = true;
            }
        }

        // CALCULAR TOTAL
        private void CalcularTotal(object? sender, EventArgs e)
        {
            decimal.TryParse(txtCostoManoObra.Text.Trim(), out decimal manoObra);
            decimal.TryParse(txtCostoRepuestos.Text.Trim(), out decimal repuestos);

            txtTotal.Text = (manoObra + repuestos).ToString("0.00");
        }

        // VALIDAR Y CONSTRUIR TRABAJO
        private TrabajoDTO? ObtenerDatosTrabajo()
        {
            if (cmbVehiculo.SelectedValue == null ||
                !int.TryParse(cmbVehiculo.SelectedValue.ToString(), out int vehiculoId))
            {
                MessageBox.Show("Seleccione un vehículo.");
                return null;
            }

            if (cmbServicio.SelectedValue == null ||
                !int.TryParse(cmbServicio.SelectedValue.ToString(), out int serviciosId))
            {
                MessageBox.Show("Seleccione un servicio.");
                return null;
            }

            if (dtpFechaSalida.Checked &&
                dtpFechaIngreso.Checked &&
                dtpFechaSalida.Value.Date < dtpFechaIngreso.Value.Date)
            {
                MessageBox.Show("La fecha de salida no puede ser anterior a la fecha de ingreso.");
                return null;
            }

            if (!decimal.TryParse(txtCostoManoObra.Text.Trim(), out decimal manoObra)
                || manoObra < 0)
            {
                MessageBox.Show("Ingrese un costo de mano de obra válido.");
                return null;
            }

            if (!decimal.TryParse(txtCostoRepuestos.Text.Trim(), out decimal repuestos)
                || repuestos < 0)
            {
                MessageBox.Show("Ingrese un costo de repuestos válido.");
                return null;
            }

            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estado.");
                return null;
            }

            return new TrabajoDTO
            {
                TrabajoId = trabajoSeleccionadoId ?? 0,
                VehiculoId = vehiculoId,

                FechaIngreso = dtpFechaIngreso.Checked
                    ? DateOnly.FromDateTime(dtpFechaIngreso.Value)
                    : null,

                FechaSalida = dtpFechaSalida.Checked
                    ? DateOnly.FromDateTime(dtpFechaSalida.Value)
                    : null,

                Descripcion = txtDescripcion.Text.Trim(),

                CostoManoObra = manoObra,
                CostoRepuestos = repuestos,
                Total = manoObra + repuestos,

                Estado = cmbEstado.SelectedItem.ToString(),

                ServiciosId = serviciosId
            };
        }

        // REGISTRAR TRABAJO
        private async Task RegistrarTrabajo()
        {
            TrabajoDTO? nuevoTrabajo = ObtenerDatosTrabajo();

            if (nuevoTrabajo == null)
                return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync("api/Trabajos", nuevoTrabajo);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Trabajo registrado correctamente.");

                    await CargarTrabajos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo registrar el trabajo.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el trabajo.\n" + ex.Message);
            }
        }

        // EDITAR TRABAJO
        private async Task EditarTrabajo()
        {
            TrabajoDTO? trabajoActualizado = ObtenerDatosTrabajo();

            if (trabajoActualizado == null)
                return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Trabajos/{trabajoSeleccionadoId}",
                        trabajoActualizado);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Trabajo actualizado correctamente.");

                    await CargarTrabajos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo actualizar el trabajo.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el trabajo.\n" + ex.Message);
            }
        }

        // ELIMINAR TRABAJO
        private async void btnEliminarTrabajo_Click(object sender, EventArgs e)
        {
            if (trabajoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un trabajo para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este trabajo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Trabajos/{trabajoSeleccionado.TrabajoId}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Trabajo eliminado correctamente.");

                    await CargarTrabajos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el trabajo.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el trabajo.\n" + ex.Message);
            }
        }

        // LIMPIAR CAMPOS
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            cmbVehiculo.SelectedIndex = -1;
            cmbServicio.SelectedIndex = -1;

            dtpFechaIngreso.Value = DateTime.Today;
            dtpFechaIngreso.Checked = true;

            dtpFechaSalida.Value = DateTime.Today;
            dtpFechaSalida.Checked = false;

            txtDescripcion.Clear();
            txtCostoManoObra.Clear();
            txtCostoRepuestos.Clear();
            txtTotal.Clear();

            cmbEstado.SelectedIndex = -1;

            trabajoSeleccionadoId = null;
            trabajoSeleccionado = null;

            dgvTrabajos.ClearSelection();

            btnRegistrarTrabajo.Text = "Registrar trabajo";
        }
    }
}
