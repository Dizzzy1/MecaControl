using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MecaControlRD.WinForm
{
    public partial class FormClientes : Form
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7010/")
        };

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        // Guarda el ID del cliente que estamos editando.
        private int? clienteIdEnEdicion = null;

        // Conserva el texto original del botón.
        private string textoOriginalRegistrar = "";

        public FormClientes()
        {
            InitializeComponent();

            textoOriginalRegistrar = btnRegistrarCliente.Text;

            btnRegistrarCliente.Click += btnRegistrarCliente_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnEditarCliente.Click += btnEditarCliente_Click;
            btnEliminarCliente.Click += btnEliminarCliente_Click;
        }

        private async void FormClientes_Load(object sender, EventArgs e)
        {
            await CargarClientesAsync();
        }

        private async Task CargarClientesAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                dgvClientes.DataSource = null;

                using HttpResponseMessage response =
                    await httpClient.GetAsync("api/Clientes");

                response.EnsureSuccessStatusCode();

                await using Stream contenido =
                    await response.Content.ReadAsStreamAsync();

                var resultado =
                    await JsonSerializer.DeserializeAsync<
                        RespuestaApi<List<ClienteDto>>>(
                            contenido, jsonOptions);

                List<ClienteDto> clientes =
                    resultado?.Value ?? new();

                dgvClientes.AutoGenerateColumns = true;
                dgvClientes.DataSource = clientes;

                if (dgvClientes.Columns["ClienteId"] != null)
                    dgvClientes.Columns["ClienteId"].HeaderText = "ID";

                if (dgvClientes.Columns["Nombre"] != null)
                    dgvClientes.Columns["Nombre"].HeaderText = "Nombre";

                if (dgvClientes.Columns["Apellido"] != null)
                    dgvClientes.Columns["Apellido"].HeaderText = "Apellido";

                if (dgvClientes.Columns["Telefono"] != null)
                    dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";

                if (dgvClientes.Columns["Direccion"] != null)
                    dgvClientes.Columns["Direccion"].HeaderText = "Dirección";

                if (dgvClientes.Columns["Fecharegistro"] != null)
                {
                    dgvClientes.Columns["Fecharegistro"].HeaderText =
                        "Fecha de registro";

                    dgvClientes.Columns["Fecharegistro"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                lblRegistrarClientes.Text =
                    $"Clientes registrados: {clientes.Count}";
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "No se pudo conectar con la API.\n\n" + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    "Error al leer los datos de clientes.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al cargar los clientes.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // REGISTRAR O ACTUALIZAR CLIENTE
        private async void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show(
                    "Debes completar todos los campos.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                btnRegistrarCliente.Enabled = false;
                Cursor = Cursors.WaitCursor;

                HttpResponseMessage response;

                if (clienteIdEnEdicion.HasValue)
                {
                    // ACTUALIZAR CLIENTE EXISTENTE
                    var clienteActualizado = new
                    {
                        ClienteId = clienteIdEnEdicion.Value,
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        Fecharegistro = fechaRegistroEnEdicion
                    };

                    response = await httpClient.PutAsJsonAsync(
                        $"api/Clientes/{clienteIdEnEdicion.Value}",
                        clienteActualizado);
                }
                else
                {
                    // REGISTRAR CLIENTE NUEVO
                    var nuevoCliente = new
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        Fecharegistro = DateOnly.FromDateTime(DateTime.Today)
                    };

                    response = await httpClient.PostAsJsonAsync(
                        "api/Clientes", nuevoCliente);
                }

                using (response)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string error =
                            await response.Content.ReadAsStringAsync();

                        MessageBox.Show(
                            $"No se pudo guardar el cliente.\n\n{error}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }
                }

                bool estabaEditando = clienteIdEnEdicion.HasValue;

                MessageBox.Show(
                    estabaEditando
                        ? "Cliente actualizado correctamente."
                        : "Cliente registrado correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();

                await CargarClientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al guardar el cliente.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRegistrarCliente.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // CARGAR CLIENTE SELECCIONADO PARA EDITAR
        private DateOnly? fechaRegistroEnEdicion = null;

        private void btnEditarCliente_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not ClienteDto cliente)
            {
                MessageBox.Show(
                    "Selecciona un cliente de la tabla para editar.",
                    "Seleccionar cliente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            clienteIdEnEdicion = cliente.ClienteId;
            fechaRegistroEnEdicion = cliente.Fecharegistro;

            txtNombre.Text = cliente.Nombre ?? "";
            txtApellido.Text = cliente.Apellido ?? "";
            txtTelefono.Text = cliente.Telefono ?? "";
            txtDireccion.Text = cliente.Direccion ?? "";

            btnRegistrarCliente.Text = "Guardar cambios";

            MessageBox.Show(
                $"Editando cliente ID: {cliente.ClienteId}",
                "Modo edición",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();

            // Salir del modo edición.
            clienteIdEnEdicion = null;
            fechaRegistroEnEdicion = null;

            btnRegistrarCliente.Text = textoOriginalRegistrar;

            txtNombre.Focus();
        }


        private async void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not ClienteDto cliente)
            {
                MessageBox.Show(
                    "Selecciona un cliente de la tabla para eliminar.",
                    "Seleccionar cliente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                $"¿Estás seguro de que deseas eliminar este cliente?\n\n" +
                $"ID: {cliente.ClienteId}\n" +
                $"Nombre: {cliente.Nombre} {cliente.Apellido}",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                btnEliminarCliente.Enabled = false;
                Cursor = Cursors.WaitCursor;

                using HttpResponseMessage response =
                    await httpClient.DeleteAsync(
                        $"api/Clientes/{cliente.ClienteId}");

                if (!response.IsSuccessStatusCode)
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"No se pudo eliminar el cliente.\n\n{error}",
                        "Error al eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Si estábamos editando ese mismo cliente, cancelar edición.
                if (clienteIdEnEdicion == cliente.ClienteId)
                {
                    LimpiarCampos();
                }

                MessageBox.Show(
                    "Cliente eliminado correctamente.",
                    "Eliminación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await CargarClientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al eliminar el cliente.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnEliminarCliente.Enabled = true;
                Cursor = Cursors.Default;
            }
        }


        private sealed class RespuestaApi<T>
        {
            public T? Value { get; set; }
        }

        private sealed class ClienteDto
        {
            public int ClienteId { get; set; }
            public string? Nombre { get; set; }
            public string? Apellido { get; set; }
            public string? Telefono { get; set; }
            public string? Direccion { get; set; }
            public DateOnly? Fecharegistro { get; set; }
        }

    }
}
