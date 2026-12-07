namespace MecaControlRD.WinForm
{
    partial class FormClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRegistrarClientes = new Label();
            lblNombre = new Label();
            pnlGestionClientes2 = new Panel();
            btnLimpiar = new Button();
            btnEliminarCliente = new Button();
            btnEditarCliente = new Button();
            btnRegistrarCliente = new Button();
            lblDireccion = new Label();
            lblTelefono = new Label();
            lblApellido = new Label();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            dgvClientes = new DataGridView();
            pnlRegistro = new Panel();
            panel1 = new Panel();
            pnlGestionClientes2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnlRegistro.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblRegistrarClientes
            // 
            lblRegistrarClientes.AutoSize = true;
            lblRegistrarClientes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRegistrarClientes.ForeColor = Color.DodgerBlue;
            lblRegistrarClientes.Location = new Point(24, 10);
            lblRegistrarClientes.Name = "lblRegistrarClientes";
            lblRegistrarClientes.Size = new Size(159, 25);
            lblRegistrarClientes.TabIndex = 0;
            lblRegistrarClientes.Text = "Registrar clientes";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 11F);
            lblNombre.ForeColor = SystemColors.ControlText;
            lblNombre.Location = new Point(24, 63);
            lblNombre.Name = "lblNombre";
            lblNombre.RightToLeft = RightToLeft.No;
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlGestionClientes2
            // 
            pnlGestionClientes2.BackColor = Color.White;
            pnlGestionClientes2.Controls.Add(btnLimpiar);
            pnlGestionClientes2.Controls.Add(btnEliminarCliente);
            pnlGestionClientes2.Controls.Add(btnEditarCliente);
            pnlGestionClientes2.Controls.Add(btnRegistrarCliente);
            pnlGestionClientes2.Controls.Add(lblRegistrarClientes);
            pnlGestionClientes2.Controls.Add(lblDireccion);
            pnlGestionClientes2.Controls.Add(lblTelefono);
            pnlGestionClientes2.Controls.Add(lblApellido);
            pnlGestionClientes2.Controls.Add(txtDireccion);
            pnlGestionClientes2.Controls.Add(txtTelefono);
            pnlGestionClientes2.Controls.Add(txtApellido);
            pnlGestionClientes2.Controls.Add(txtNombre);
            pnlGestionClientes2.Controls.Add(lblNombre);
            pnlGestionClientes2.Location = new Point(15, 17);
            pnlGestionClientes2.Name = "pnlGestionClientes2";
            pnlGestionClientes2.Size = new Size(541, 433);
            pnlGestionClientes2.TabIndex = 5;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.WhiteSmoke;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.Location = new Point(416, 318);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(104, 49);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminarCliente
            // 
            btnEliminarCliente.BackColor = Color.RosyBrown;
            btnEliminarCliente.Cursor = Cursors.Hand;
            btnEliminarCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarCliente.ForeColor = Color.Black;
            btnEliminarCliente.Location = new Point(285, 318);
            btnEliminarCliente.Name = "btnEliminarCliente";
            btnEliminarCliente.Size = new Size(104, 49);
            btnEliminarCliente.TabIndex = 11;
            btnEliminarCliente.Text = "Eliminar";
            btnEliminarCliente.UseVisualStyleBackColor = false;
            // 
            // btnEditarCliente
            // 
            btnEditarCliente.BackColor = Color.Moccasin;
            btnEditarCliente.Cursor = Cursors.Hand;
            btnEditarCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarCliente.ForeColor = Color.Black;
            btnEditarCliente.Location = new Point(153, 318);
            btnEditarCliente.Name = "btnEditarCliente";
            btnEditarCliente.Size = new Size(104, 49);
            btnEditarCliente.TabIndex = 10;
            btnEditarCliente.Text = "Editar";
            btnEditarCliente.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarCliente
            // 
            btnRegistrarCliente.BackColor = Color.MediumAquamarine;
            btnRegistrarCliente.Cursor = Cursors.Hand;
            btnRegistrarCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarCliente.ForeColor = Color.Black;
            btnRegistrarCliente.Location = new Point(24, 318);
            btnRegistrarCliente.Name = "btnRegistrarCliente";
            btnRegistrarCliente.Size = new Size(104, 49);
            btnRegistrarCliente.TabIndex = 9;
            btnRegistrarCliente.Text = "Registrar";
            btnRegistrarCliente.UseVisualStyleBackColor = false;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 11F);
            lblDireccion.Location = new Point(24, 250);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 8;
            lblDireccion.Text = "Direccion:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 11F);
            lblTelefono.Location = new Point(24, 189);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Telefono:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 11F);
            lblApellido.Location = new Point(24, 122);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 6;
            lblApellido.Text = "Apellido:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(107, 251);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(150, 23);
            txtDireccion.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(107, 190);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(150, 23);
            txtTelefono.TabIndex = 4;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(107, 123);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(150, 23);
            txtApellido.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(107, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 23);
            txtNombre.TabIndex = 2;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.Location = new Point(0, 0);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(556, 433);
            dgvClientes.TabIndex = 6;
            // 
            // pnlRegistro
            // 
            pnlRegistro.Controls.Add(panel1);
            pnlRegistro.Controls.Add(pnlGestionClientes2);
            pnlRegistro.Dock = DockStyle.Fill;
            pnlRegistro.Location = new Point(0, 0);
            pnlRegistro.Name = "pnlRegistro";
            pnlRegistro.Size = new Size(1216, 529);
            pnlRegistro.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvClientes);
            panel1.Location = new Point(581, 17);
            panel1.Name = "panel1";
            panel1.Size = new Size(556, 433);
            panel1.TabIndex = 8;
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1216, 529);
            Controls.Add(pnlRegistro);
            Name = "FormClientes";
            Text = "FormClientes";
            Load += FormClientes_Load;
            pnlGestionClientes2.ResumeLayout(false);
            pnlGestionClientes2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            pnlRegistro.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblRegistrarClientes;
        private Label lblNombre;
        private Panel pnlGestionClientes2;
        private Label lblDireccion;
        private Label lblTelefono;
        private Label lblApellido;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Button btnRegistrarCliente;
        private DataGridView dgvClientes;
        private Button btnLimpiar;
        private Button btnEliminarCliente;
        private Button btnEditarCliente;
        private Panel pnlRegistro;
        private Panel panel1;
    }
}