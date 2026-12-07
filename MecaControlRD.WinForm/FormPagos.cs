using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormPagos : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private int? pagoSeleccionadoId = null;
        private PagoDTO? pagoSeleccionado = null;

        public class PagoDTO
        {
            public int PagoId { get; set; }
            public int? TrabajoId { get; set; }
            public DateOnly? FechaPago { get; set; }
            public decimal? Monto { get; set; }
        }

        public class PagosResponse
        {
            public List<PagoDTO> Value { get; set; } = new();
        }

        public FormPagos()
        {
            InitializeComponent();

            Load += FormPagos_Load;

            dgvPagos.CellClick += dgvPagos_CellClick;

            btnRegistrarPago.Click += btnRegistrarPago_Click;
            btnEditarPago.Click += btnEditarPago_Click;
            btnEliminarPago.Click += btnEliminarPago_Click;
            btnLimpiar.Click += btnLimpiar_Click;
        }

        // CARGAR FORMULARIO
        private async void FormPagos_Load(object sender, EventArgs e)
        {
            await CargarPagos();
        }

        // CONSULTAR PAGOS
        private async Task CargarPagos()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Pagos");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<PagosResponse>(jsonOptions);

                dgvPagos.DataSource = resultado?.Value;

                dgvPagos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los pagos.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // SELECCIONAR PAGO (SIN CARGAR LOS CAMPOS)
        private void dgvPagos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPagos.Rows[e.RowIndex].DataBoundItem is PagoDTO pago)
            {
                pagoSeleccionado = pago;
            }
        }

        // BOTÓN EDITAR: CARGAR DATOS EN LOS CAMPOS
        private void btnEditarPago_Click(object sender, EventArgs e)
        {
            if (pagoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un pago para editar.");
                return;
            }

            pagoSeleccionadoId = pagoSeleccionado.PagoId;

            txtTrabajoID.Text =
                pagoSeleccionado.TrabajoId?.ToString() ?? "";

            dtpFechaPago.Value = pagoSeleccionado.FechaPago.HasValue
                ? pagoSeleccionado.FechaPago.Value.ToDateTime(TimeOnly.MinValue)
                : DateTime.Today;

            txtMonto.Text =
                pagoSeleccionado.Monto?.ToString() ?? "";

            btnRegistrarPago.Text = "Confirmar";
        }

        // REGISTRAR O CONFIRMAR EDICIÓN
        private async void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (pagoSeleccionadoId != null)
            {
                await EditarPago();
            }
            else
            {
                await RegistrarPago();
            }
        }

        // REGISTRAR PAGO
        private async Task RegistrarPago()
        {
            if (!int.TryParse(txtTrabajoID.Text.Trim(), out int trabajoId))
            {
                MessageBox.Show("Ingrese un TrabajoID válido.");
                return;
            }

            if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.");
                return;
            }

            var nuevoPago = new
            {
                TrabajoId = trabajoId,
                FechaPago = DateOnly.FromDateTime(dtpFechaPago.Value),
                Monto = monto
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync("api/Pagos", nuevoPago);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Pago registrado correctamente.");

                    await CargarPagos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo registrar el pago.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el pago.\n" + ex.Message
                );
            }
        }

        // EDITAR PAGO
        private async Task EditarPago()
        {
            if (!int.TryParse(txtTrabajoID.Text.Trim(), out int trabajoId))
            {
                MessageBox.Show("Ingrese un TrabajoID válido.");
                return;
            }

            if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.");
                return;
            }

            var pagoActualizado = new
            {
                PagoId = pagoSeleccionadoId.Value,
                TrabajoId = trabajoId,
                FechaPago = DateOnly.FromDateTime(dtpFechaPago.Value),
                Monto = monto
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Pagos/{pagoSeleccionadoId}",
                        pagoActualizado
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Pago actualizado correctamente.");

                    await CargarPagos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo actualizar el pago.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el pago.\n" + ex.Message
                );
            }
        }

        // ELIMINAR PAGO
        private async void btnEliminarPago_Click(object sender, EventArgs e)
        {
            if (pagoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un pago para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este pago?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Pagos/{pagoSeleccionado.PagoId}"
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Pago eliminado correctamente.");

                    await CargarPagos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el pago.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el pago.\n" + ex.Message
                );
            }
        }

        // BOTÓN LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // LIMPIAR CAMPOS Y RESTABLECER FORMULARIO
        private void LimpiarCampos()
        {
            txtTrabajoID.Clear();
            txtMonto.Clear();

            dtpFechaPago.Value = DateTime.Today;

            pagoSeleccionadoId = null;
            pagoSeleccionado = null;

            dgvPagos.ClearSelection();

            btnRegistrarPago.Text = "Registrar pago";
        }
    }
}
