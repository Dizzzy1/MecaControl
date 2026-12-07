using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormServicios : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private int? servicioSeleccionadoId = null;
        private ServicioDTO? servicioSeleccionado = null;

        public class ServicioDTO
        {
            public int ServiciosId { get; set; }
            public string? NombreServicio { get; set; }
            public decimal? PrecioBase { get; set; }
            public string? TiempoEstimado { get; set; }
        }

        public class ServiciosResponse
        {
            public List<ServicioDTO> Value { get; set; } = new();
        }

        public FormServicios()
        {
            InitializeComponent();

            Load += FormServicios_Load;
            dgvServicios.CellClick += dgvServicios_CellClick;

            btnRegistrarServicio.Click += btnRegistrarServicio_Click;
            btnEditarServicio.Click += btnEditarServicio_Click;
            btnEliminarServicio.Click += btnEliminarServicio_Click;
            btnLimpiar.Click += btnLimpiar_Click;
        }

        private async void FormServicios_Load(object sender, EventArgs e)
        {
            await CargarServicios();
        }

        private async Task CargarServicios()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Servicios");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<ServiciosResponse>(jsonOptions);

                dgvServicios.DataSource = resultado?.Value;
                dgvServicios.ClearSelection();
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

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvServicios.Rows[e.RowIndex].DataBoundItem is ServicioDTO servicio)
            {
                servicioSeleccionado = servicio;
            }
        }

        private void btnEditarServicio_Click(object sender, EventArgs e)
        {
            if (servicioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un servicio para editar.");
                return;
            }

            servicioSeleccionadoId = servicioSeleccionado.ServiciosId;

            txtNombreServicio.Text = servicioSeleccionado.NombreServicio ?? "";
            txtPrecioBase.Text = servicioSeleccionado.PrecioBase?.ToString() ?? "";
            txtTiempoEstimado.Text = servicioSeleccionado.TiempoEstimado ?? "";

            btnRegistrarServicio.Text = "Confirmar";
        }

        private async void btnRegistrarServicio_Click(object sender, EventArgs e)
        {
            if (servicioSeleccionadoId != null)
                await EditarServicio();
            else
                await RegistrarServicio();
        }

        private async Task RegistrarServicio()
        {
            if (string.IsNullOrWhiteSpace(txtNombreServicio.Text))
            {
                MessageBox.Show("Ingrese el nombre del servicio.");
                return;
            }

            if (!decimal.TryParse(txtPrecioBase.Text.Trim(), out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTiempoEstimado.Text))
            {
                MessageBox.Show("Ingrese el tiempo estimado.");
                return;
            }

            var nuevoServicio = new
            {
                NombreServicio = txtNombreServicio.Text.Trim(),
                PrecioBase = precio,
                TiempoEstimado = txtTiempoEstimado.Text.Trim()
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync("api/Servicios", nuevoServicio);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Servicio registrado correctamente.");

                    await CargarServicios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo registrar el servicio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el servicio.\n" + ex.Message);
            }
        }

        private async Task EditarServicio()
        {
            if (!decimal.TryParse(txtPrecioBase.Text.Trim(), out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingrese un precio válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreServicio.Text) ||
                string.IsNullOrWhiteSpace(txtTiempoEstimado.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            var servicioActualizado = new
            {
                ServiciosId = servicioSeleccionadoId.Value,
                NombreServicio = txtNombreServicio.Text.Trim(),
                PrecioBase = precio,
                TiempoEstimado = txtTiempoEstimado.Text.Trim()
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Servicios/{servicioSeleccionadoId}",
                        servicioActualizado);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Servicio actualizado correctamente.");

                    await CargarServicios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo actualizar el servicio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el servicio.\n" + ex.Message);
            }
        }

        private async void btnEliminarServicio_Click(object sender, EventArgs e)
        {
            if (servicioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un servicio para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este servicio?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Servicios/{servicioSeleccionado.ServiciosId}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Servicio eliminado correctamente.");

                    await CargarServicios();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el servicio.\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el servicio.\n" + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombreServicio.Clear();
            txtPrecioBase.Clear();
            txtTiempoEstimado.Clear();

            servicioSeleccionadoId = null;
            servicioSeleccionado = null;

            dgvServicios.ClearSelection();

            btnRegistrarServicio.Text = "Registrar servicio";
        }
    }
}
