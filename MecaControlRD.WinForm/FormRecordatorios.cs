using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormRecordatorios : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private int? recordatorioSeleccionadoId = null;
        private RecordatorioDTO? recordatorioSeleccionado = null;

        public class RecordatorioDTO
        {
            public int RecordatorioId { get; set; }
            public int? TrabajoId { get; set; }
            public DateOnly? FechaEnvio { get; set; }
        }

        public class RecordatoriosResponse
        {
            public List<RecordatorioDTO> Value { get; set; } = new();
        }

        public FormRecordatorios()
        {
            InitializeComponent();

            Load += FormRecordatorios_Load;

            dgvRecordatorios.CellClick += dgvRecordatorios_CellClick;

            btnRegistrarRecordatorio.Click += btnRegistrarRecordatorio_Click;
            btnEditarRecordatorio.Click += btnEditarRecordatorio_Click;
            btnEliminarRecordatorio.Click += btnEliminarRecordatorio_Click;
            btnLimpiar.Click += btnLimpiar_Click;
        }

        private async void FormRecordatorios_Load(object sender, EventArgs e)
        {
            await CargarRecordatorios();
        }

        // CARGAR RECORDATORIOS
        private async Task CargarRecordatorios()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Recordatorios");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<RecordatoriosResponse>(jsonOptions);

                dgvRecordatorios.DataSource = resultado?.Value;

                dgvRecordatorios.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los recordatorios.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECCIONAR RECORDATORIO
        private void dgvRecordatorios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvRecordatorios.Rows[e.RowIndex].DataBoundItem
                is RecordatorioDTO recordatorio)
            {
                recordatorioSeleccionado = recordatorio;
            }
        }

        // PREPARAR EDICIÓN
        private void btnEditarRecordatorio_Click(object sender, EventArgs e)
        {
            if (recordatorioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un recordatorio para editar.");
                return;
            }

            recordatorioSeleccionadoId =
                recordatorioSeleccionado.RecordatorioId;

            txtTrabajoID.Text =
                recordatorioSeleccionado.TrabajoId?.ToString() ?? "";

            dtpFechaEnvio.Value =
                recordatorioSeleccionado.FechaEnvio.HasValue
                    ? recordatorioSeleccionado.FechaEnvio.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.Today;

            btnRegistrarRecordatorio.Text = "Confirmar";
        }

        // REGISTRAR O CONFIRMAR EDICIÓN
        private async void btnRegistrarRecordatorio_Click(object sender, EventArgs e)
        {
            if (recordatorioSeleccionadoId != null)
                await EditarRecordatorio();
            else
                await RegistrarRecordatorio();
        }

        // REGISTRAR
        private async Task RegistrarRecordatorio()
        {
            if (!int.TryParse(txtTrabajoID.Text.Trim(), out int trabajoId))
            {
                MessageBox.Show("Ingrese un TrabajoID válido.");
                return;
            }

            var nuevoRecordatorio = new
            {
                TrabajoId = trabajoId,
                FechaEnvio = DateOnly.FromDateTime(dtpFechaEnvio.Value)
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync(
                        "api/Recordatorios",
                        nuevoRecordatorio);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Recordatorio registrado correctamente.");

                    await CargarRecordatorios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo registrar el recordatorio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el recordatorio.\n" + ex.Message);
            }
        }

        // EDITAR
        private async Task EditarRecordatorio()
        {
            if (!int.TryParse(txtTrabajoID.Text.Trim(), out int trabajoId))
            {
                MessageBox.Show("Ingrese un TrabajoID válido.");
                return;
            }

            var recordatorioActualizado = new
            {
                RecordatorioId = recordatorioSeleccionadoId.Value,
                TrabajoId = trabajoId,
                FechaEnvio = DateOnly.FromDateTime(dtpFechaEnvio.Value)
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Recordatorios/{recordatorioSeleccionadoId}",
                        recordatorioActualizado);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Recordatorio actualizado correctamente.");

                    await CargarRecordatorios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo actualizar el recordatorio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el recordatorio.\n" + ex.Message);
            }
        }

        // ELIMINAR
        private async void btnEliminarRecordatorio_Click(object sender, EventArgs e)
        {
            if (recordatorioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un recordatorio para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este recordatorio?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Recordatorios/{recordatorioSeleccionado.RecordatorioId}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Recordatorio eliminado correctamente.");

                    await CargarRecordatorios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el recordatorio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el recordatorio.\n" + ex.Message);
            }
        }

        // LIMPIAR CAMPOS
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtTrabajoID.Clear();

            dtpFechaEnvio.Value = DateTime.Today;

            recordatorioSeleccionadoId = null;
            recordatorioSeleccionado = null;

            dgvRecordatorios.ClearSelection();

            btnRegistrarRecordatorio.Text = "Registrar recordatorio";
        }
    }
}
