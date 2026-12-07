
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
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

        private int? vehiculoSeleccionadoId = null;
        private VehiculoDTO? vehiculoSeleccionado = null;
        private bool procesandoVehiculo = false;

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

            btnRegistrarVehiculo.Click += btnRegistrarVehiculo_Click;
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
                    await response.Content.ReadFromJsonAsync<VehiculosResponse>(jsonOptions);

                dgvVehiculos.DataSource = resultado?.Value;

                dgvVehiculos.ClearSelection();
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

        // SELECCIONAR VEHICULO (SIN CARGAR LOS CAMPOS)
        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvVehiculos.Rows[e.RowIndex].DataBoundItem is VehiculoDTO vehiculo)
            {
                vehiculoSeleccionado = vehiculo;
            }
        }

        // BOTON EDITAR: CARGAR DATOS EN LOS CAMPOS
        private void btnEditarVehiculo_Click(object sender, EventArgs e)
        {
            if (vehiculoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un vehículo para editar.");
                return;
            }

            vehiculoSeleccionadoId = vehiculoSeleccionado.VehiculoId;

            txtClienteID.Text =
                vehiculoSeleccionado.ClienteId?.ToString() ?? "";

            txtApellido.Text =
                vehiculoSeleccionado.Marca ?? "";

            txtTelefono.Text =
                vehiculoSeleccionado.Modelo ?? "";

            txtDireccion.Text =
                vehiculoSeleccionado.Anio?.ToString() ?? "";

            textBox1.Text =
                vehiculoSeleccionado.Placa ?? "";

            textBox2.Text =
                vehiculoSeleccionado.Color ?? "";

            btnRegistrarVehiculo.Text = "Confirmar";
        }

        // REGISTRAR O CONFIRMAR EDICION
        private async void btnRegistrarVehiculo_Click(object sender, EventArgs e)
        {
            if (procesandoVehiculo)
                return;

            procesandoVehiculo = true;
            btnRegistrarVehiculo.Enabled = false;

            try
            {
                if (vehiculoSeleccionadoId != null)
                {
                    await EditarVehiculo();
                }
                else
                {
                    await RegistrarVehiculo();
                }
            }
            finally
            {
                procesandoVehiculo = false;
                btnRegistrarVehiculo.Enabled = true;
            }
        }
        // VALIDAR CAMPOS
        private bool ValidarCampos(out int clienteId, out int? anio)
        {
            clienteId = 0;
            anio = null;

            if (!int.TryParse(txtClienteID.Text.Trim(), out clienteId))
            {
                MessageBox.Show("Ingrese un ClienteID válido.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese la marca del vehículo.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el modelo del vehículo.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                if (!int.TryParse(txtDireccion.Text.Trim(), out int anioIngresado))
                {
                    MessageBox.Show("Ingrese un año válido.");
                    return false;
                }

                anio = anioIngresado;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Ingrese la placa del vehículo.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Ingrese el color del vehículo.");
                return false;
            }

            return true;
        }

        // REGISTRAR VEHICULO
        private async Task RegistrarVehiculo()
        {
            if (!ValidarCampos(out int clienteId, out int? anio))
                return;

            var nuevoVehiculo = new
            {
                ClienteId = clienteId,
                Marca = txtApellido.Text.Trim(),
                Modelo = txtTelefono.Text.Trim(),
                Anio = anio,
                Placa = textBox1.Text.Trim(),
                Color = textBox2.Text.Trim()
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync("api/Vehiculos", nuevoVehiculo);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Vehículo registrado correctamente.");

                    await CargarVehiculos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo registrar el vehículo.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el vehículo.\n" + ex.Message
                );
            }
        }

        // EDITAR VEHICULO
        private async Task EditarVehiculo()
        {
            if (!ValidarCampos(out int clienteId, out int? anio))
                return;

            var vehiculoActualizado = new
            {
                VehiculoId = vehiculoSeleccionadoId.Value,
                ClienteId = clienteId,
                Marca = txtApellido.Text.Trim(),
                Modelo = txtTelefono.Text.Trim(),
                Anio = anio,
                Placa = textBox1.Text.Trim(),
                Color = textBox2.Text.Trim()
            };

            try
            {
                using HttpResponseMessage response =
                    await httpClient.PutAsJsonAsync(
                        $"api/Vehiculos/{vehiculoSeleccionadoId}",
                        vehiculoActualizado
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Vehículo actualizado correctamente.");

                    await CargarVehiculos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo actualizar el vehículo.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el vehículo.\n" + ex.Message
                );
            }
        }

        // ELIMINAR VEHICULO
        private async void btnEliminarVehiculo_Click(object sender, EventArgs e)
        {
            if (vehiculoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un vehículo para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este vehículo?",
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
                        $"api/Vehiculos/{vehiculoSeleccionado.VehiculoId}"
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Vehículo eliminado correctamente.");

                    await CargarVehiculos();
                    LimpiarCampos();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "No se pudo eliminar el vehículo.\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el vehículo.\n" + ex.Message
                );
            }
        }

        // BOTON LIMPIAR
        private void btnLimpiar2_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // LIMPIAR CAMPOS Y RESTABLECER FORMULARIO
        private void LimpiarCampos()
        {
            txtClienteID.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            textBox1.Clear();
            textBox2.Clear();

            vehiculoSeleccionadoId = null;
            vehiculoSeleccionado = null;

            dgvVehiculos.ClearSelection();

            btnRegistrarVehiculo.Text = "Registrar vehículo";
        }
    }
}
