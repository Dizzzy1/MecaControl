namespace MecaControlRD.WinForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTrabajos_Click(object sender, EventArgs e)
        {

        }

        private void btnClientes_Click(object sender, EventArgs e)

        {


        }

        private void btnServicios_Click(object sender, EventArgs e)
        {

        }

        private void btnInicio1_Click(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = true;
            pnlCardVehiculos.Visible = true;
            pnlCardTrabajos.Visible = true;
            pnlCardPagos.Visible = true;

            pnlActividadReciente.Controls.Clear();

            lblTitulo.Text = "Panel principal";
        }

        private void btnClientes_Click_1(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            FormClientes formulario = new FormClientes();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();

            lblTitulo.Text = "Gestión de Clientes";
        }

        private void pnlContenido_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            FormVehiculos formulario = new FormVehiculos();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            FormPagos formulario = new FormPagos();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();

        }

        private void btnTrabajos_Click_1(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            FormTrabajos formulario = new FormTrabajos();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();
        }

        private void btnServicios_Click_1(object sender, EventArgs e)
        {
            pnlCardClientes.Visible = false;
            pnlCardVehiculos.Visible = false;
            pnlCardTrabajos.Visible = false;
            pnlCardPagos.Visible = false;

            FormServicios formulario = new FormServicios();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnlActividadReciente.Controls.Clear();
            pnlActividadReciente.Controls.Add(formulario);

            formulario.Show();
        }
    }
}
