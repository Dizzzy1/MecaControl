using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormVehiculos : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private int? vehiculoSeleccionadoId;
        private bool cargandoDatos = false;

        // DTO PARA RECIBIR LOS VEHICULOS DE LA API
        public class VehiculoDTO
        {
            public int VehiculoId { get; set; }
            public int? ClienteId { get; set; }
            public string? Marca { get; set; }
            public string? Modelo { get; set; }
            public int? Anio { get; set; }
            public string? Placa { get; set; }
            public string? Color { get; set; }
        }
        public class VehiculosResponse
        {
            public List<VehiculoDTO> Value { get; set; } = new();
        }
        public FormVehiculos()
        {
            InitializeComponent();

            Load += FormVehiculos_Load;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            btnEditarVehiculo.Click += btnEditarVehiculo_Click;
            btnEliminarVehiculo.Click += btnEliminarVehiculo_Click;
            btnLimpiar2.Click += btnLimpiar2_Click;
        }

        // CARGAR FORMULARIO
        private async void FormVehiculos_Load(object sender, EventArgs e)
        {
            await CargarVehiculos();
        }

        // CONSULTAR VEHICULOS
        private async Task CargarVehiculos()
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Vehiculos");

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<VehiculosResponse>();

                dgvVehiculos.DataSource = resultado?.Value;

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los vehículos.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        // SELECCIONAR VEHICULO EN EL DATAGRIDVIEW
        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvVehiculos.Rows[e.RowIndex].DataBoundItem is not VehiculoDTO vehiculo)
                return;

            vehiculoSeleccionadoId = vehiculo.VehiculoId;

            txtClienteID.Text = vehiculo.ClienteId?.ToString() ?? "";
            txtApellido.Text = vehiculo.Marca ?? "";
            txtTelefono.Text = vehiculo.Modelo ?? "";
            txtDireccion.Text = vehiculo.Anio?.ToString() ?? "";
            textBox1.Text = vehiculo.Placa ?? "";
            textBox2.Text = vehiculo.Color ?? "";
        }

        // VALIDAR DATOS
        private bool ValidarCampos(out int clienteId, out int? anio)
        {
            clienteId = 0;
            anio = null;

            if (string.IsNullOrWhiteSpace(txtClienteID.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Debes completar el ID del cliente, marca, modelo, placa y color.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!int.TryParse(txtClienteID.Text.Trim(), out clienteId) ||
                clienteId <= 0)
            {
                MessageBox.Show(
                    "El ID del cliente debe ser válido.",
                    "ID incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                if (!int.TryParse(txtDireccion.Text.Trim(), out int anioIngresado) ||
                    anioIngresado <= 0)
                {
                    MessageBox.Show(
                        "El año debe ser un número válido.",
                        "Año incorrecto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                anio = anioIngresado;
            }

            return true;
        }

        // REGISTRAR VEHICULO
        private async void btnRegistrarVehiculo_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int clienteId, out int? anio))
                return;

            try
            {
                btnRegistrarVehiculo.Enabled = false;
                Cursor = Cursors.WaitCursor;

                var nuevoVehiculo = new
                {
                    ClienteId = clienteId,
                    Marca = txtApellido.Text.Trim(),
                    Modelo = txtTelefono.Text.Trim(),
                    Anio = anio,
                    Placa = textBox1.Text.Trim(),
                    Color = textBox2.Text.Trim()
                };

                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync(
                        "api/Vehiculos",
                        nuevoVehiculo);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        error,
                        "Error al registrar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                MessageBox.Show(
                    "Vehículo registrado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await CargarVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el vehículo.\n\n" + ex.Message);
            }
            finally
            {
                btnRegistrarVehiculo.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // EDITAR VEHICULO
        private async void btnEditarVehiculo_Click(object sender, EventArgs e)
        {
            if (vehiculoSeleccionadoId == null)
            {
                MessageBox.Show(
                    "Selecciona un vehículo de la tabla para editar.",
                    "Seleccionar vehículo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidarCampos(out int clienteId, out int? anio))
                return;

            try
            {
                btnEditarVehiculo.Enabled = false;
                Cursor = Cursors.WaitCursor;

                var vehiculo = new
                {
                    VehiculoId = vehiculoSeleccionadoId.Value,
                    ClienteId = clienteId,
                    Marca = txtApellido.Text.Trim(),
                    Modelo = txtTelefono.Text.Trim(),
                    Anio = anio,
                    Placa = textBox1.Text.Trim(),
                    Color = textBox2.Text.Trim()
                };

                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Vehiculos/{vehiculoSeleccionadoId}",
                        vehiculo);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        error,
                        "Error al editar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                MessageBox.Show(
                    "Vehículo actualizado correctamente.",
                    "Edición exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await CargarVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al editar el vehículo.\n\n" + ex.Message);
            }
            finally
            {
                btnEditarVehiculo.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // ELIMINAR VEHICULO
        private async void btnEliminarVehiculo_Click(object sender, EventArgs e)
        {
            if (vehiculoSeleccionadoId == null)
            {
                MessageBox.Show(
                    "Selecciona un vehículo de la tabla para eliminar.",
                    "Seleccionar vehículo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Estás seguro de que deseas eliminar este vehículo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                btnEliminarVehiculo.Enabled = false;
                Cursor = Cursors.WaitCursor;

                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Vehiculos/{vehiculoSeleccionadoId}");

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el vehículo.\n\n" + error,
                        "Error al eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                MessageBox.Show(
                    "Vehículo eliminado correctamente.",
                    "Eliminación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await CargarVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el vehículo.\n\n" + ex.Message);
            }
            finally
            {
                btnEliminarVehiculo.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // LIMPIAR CAMPOS
        private void LimpiarCampos()
        {
            vehiculoSeleccionadoId = null;

            txtClienteID.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            textBox1.Clear();
            textBox2.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnLimpiar2_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
