namespace MecaControlRD.WinForm
{
    partial class FormVehiculos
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
            panel1 = new Panel();
            pnldata = new Panel();
            dgvVehiculos = new DataGridView();
            pnlRegistrarVehiculos = new Panel();
            pnlGestionVehiculos2 = new Panel();
            textBox2 = new TextBox();
            lblColor = new Label();
            textBox1 = new TextBox();
            lblPlaca = new Label();
            btnLimpiar2 = new Button();
            btnEliminarVehiculo = new Button();
            btnEditarVehiculo = new Button();
            btnRegistrarVehiculo = new Button();
            lblRegistrarVehiculos = new Label();
            lblanio = new Label();
            lblModelo = new Label();
            lblMarca = new Label();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtApellido = new TextBox();
            txtClienteID = new TextBox();
            lblClienteID = new Label();
            panel1.SuspendLayout();
            pnldata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            pnlRegistrarVehiculos.SuspendLayout();
            pnlGestionVehiculos2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pnldata);
            panel1.Controls.Add(pnlRegistrarVehiculos);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1222, 594);
            panel1.TabIndex = 2;
            // 
            // pnldata
            // 
            pnldata.Controls.Add(dgvVehiculos);
            pnldata.Location = new Point(603, 38);
            pnldata.Name = "pnldata";
            pnldata.Size = new Size(544, 483);
            pnldata.TabIndex = 8;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.BackgroundColor = Color.White;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Dock = DockStyle.Fill;
            dgvVehiculos.Location = new Point(0, 0);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(544, 483);
            dgvVehiculos.TabIndex = 7;
            // 
            // pnlRegistrarVehiculos
            // 
            pnlRegistrarVehiculos.Controls.Add(pnlGestionVehiculos2);
            pnlRegistrarVehiculos.Location = new Point(29, 38);
            pnlRegistrarVehiculos.Name = "pnlRegistrarVehiculos";
            pnlRegistrarVehiculos.Size = new Size(541, 483);
            pnlRegistrarVehiculos.TabIndex = 7;
            // 
            // pnlGestionVehiculos2
            // 
            pnlGestionVehiculos2.AutoScroll = true;
            pnlGestionVehiculos2.BackColor = Color.White;
            pnlGestionVehiculos2.Controls.Add(textBox2);
            pnlGestionVehiculos2.Controls.Add(lblColor);
            pnlGestionVehiculos2.Controls.Add(textBox1);
            pnlGestionVehiculos2.Controls.Add(lblPlaca);
            pnlGestionVehiculos2.Controls.Add(btnLimpiar2);
            pnlGestionVehiculos2.Controls.Add(btnEliminarVehiculo);
            pnlGestionVehiculos2.Controls.Add(btnEditarVehiculo);
            pnlGestionVehiculos2.Controls.Add(btnRegistrarVehiculo);
            pnlGestionVehiculos2.Controls.Add(lblRegistrarVehiculos);
            pnlGestionVehiculos2.Controls.Add(lblanio);
            pnlGestionVehiculos2.Controls.Add(lblModelo);
            pnlGestionVehiculos2.Controls.Add(lblMarca);
            pnlGestionVehiculos2.Controls.Add(txtDireccion);
            pnlGestionVehiculos2.Controls.Add(txtTelefono);
            pnlGestionVehiculos2.Controls.Add(txtApellido);
            pnlGestionVehiculos2.Controls.Add(txtClienteID);
            pnlGestionVehiculos2.Controls.Add(lblClienteID);
            pnlGestionVehiculos2.Dock = DockStyle.Fill;
            pnlGestionVehiculos2.Location = new Point(0, 0);
            pnlGestionVehiculos2.Name = "pnlGestionVehiculos2";
            pnlGestionVehiculos2.Size = new Size(541, 483);
            pnlGestionVehiculos2.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(107, 333);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 23);
            textBox2.TabIndex = 16;
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Font = new Font("Segoe UI", 11F);
            lblColor.Location = new Point(35, 332);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(48, 20);
            lblColor.TabIndex = 15;
            lblColor.Text = "Color:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(107, 279);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 23);
            textBox1.TabIndex = 14;
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 11F);
            lblPlaca.Location = new Point(35, 278);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(47, 20);
            lblPlaca.TabIndex = 13;
            lblPlaca.Text = "Placa:";
            // 
            // btnLimpiar2
            // 
            btnLimpiar2.BackColor = Color.WhiteSmoke;
            btnLimpiar2.Cursor = Cursors.Hand;
            btnLimpiar2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar2.Location = new Point(409, 401);
            btnLimpiar2.Name = "btnLimpiar2";
            btnLimpiar2.Size = new Size(104, 49);
            btnLimpiar2.TabIndex = 12;
            btnLimpiar2.Text = "Limpiar";
            btnLimpiar2.UseVisualStyleBackColor = false;
            btnLimpiar2.Click += btnLimpiar2_Click;
            // 
            // btnEliminarVehiculo
            // 
            btnEliminarVehiculo.BackColor = Color.RosyBrown;
            btnEliminarVehiculo.Cursor = Cursors.Hand;
            btnEliminarVehiculo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarVehiculo.ForeColor = Color.Black;
            btnEliminarVehiculo.Location = new Point(281, 401);
            btnEliminarVehiculo.Name = "btnEliminarVehiculo";
            btnEliminarVehiculo.Size = new Size(104, 49);
            btnEliminarVehiculo.TabIndex = 11;
            btnEliminarVehiculo.Text = "Eliminar";
            btnEliminarVehiculo.UseVisualStyleBackColor = false;
            // 
            // btnEditarVehiculo
            // 
            btnEditarVehiculo.BackColor = Color.Moccasin;
            btnEditarVehiculo.Cursor = Cursors.Hand;
            btnEditarVehiculo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarVehiculo.ForeColor = Color.Black;
            btnEditarVehiculo.Location = new Point(153, 401);
            btnEditarVehiculo.Name = "btnEditarVehiculo";
            btnEditarVehiculo.Size = new Size(104, 49);
            btnEditarVehiculo.TabIndex = 10;
            btnEditarVehiculo.Text = "Editar";
            btnEditarVehiculo.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarVehiculo
            // 
            btnRegistrarVehiculo.BackColor = Color.MediumAquamarine;
            btnRegistrarVehiculo.Cursor = Cursors.Hand;
            btnRegistrarVehiculo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarVehiculo.ForeColor = Color.Black;
            btnRegistrarVehiculo.Location = new Point(24, 401);
            btnRegistrarVehiculo.Name = "btnRegistrarVehiculo";
            btnRegistrarVehiculo.Size = new Size(104, 49);
            btnRegistrarVehiculo.TabIndex = 9;
            btnRegistrarVehiculo.Text = "Registrar";
            btnRegistrarVehiculo.UseVisualStyleBackColor = false;
            btnRegistrarVehiculo.Click += btnRegistrarVehiculo_Click;
            // 
            // lblRegistrarVehiculos
            // 
            lblRegistrarVehiculos.AutoSize = true;
            lblRegistrarVehiculos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRegistrarVehiculos.ForeColor = Color.Firebrick;
            lblRegistrarVehiculos.Location = new Point(23, 9);
            lblRegistrarVehiculos.Name = "lblRegistrarVehiculos";
            lblRegistrarVehiculos.Size = new Size(174, 25);
            lblRegistrarVehiculos.TabIndex = 0;
            lblRegistrarVehiculos.Text = "Registrar vehiculos";
            // 
            // lblanio
            // 
            lblanio.AutoSize = true;
            lblanio.Font = new Font("Segoe UI", 11F);
            lblanio.Location = new Point(35, 230);
            lblanio.Name = "lblanio";
            lblanio.Size = new Size(39, 20);
            lblanio.TabIndex = 8;
            lblanio.Text = "Año:";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 11F);
            lblModelo.Location = new Point(35, 177);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(64, 20);
            lblModelo.TabIndex = 7;
            lblModelo.Text = "Modelo:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 11F);
            lblMarca.Location = new Point(35, 126);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(53, 20);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(107, 227);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(150, 23);
            txtDireccion.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(107, 178);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(150, 23);
            txtTelefono.TabIndex = 4;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(107, 126);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(150, 23);
            txtApellido.TabIndex = 3;
            // 
            // txtClienteID
            // 
            txtClienteID.Location = new Point(107, 68);
            txtClienteID.Name = "txtClienteID";
            txtClienteID.Size = new Size(150, 23);
            txtClienteID.TabIndex = 2;
            // 
            // lblClienteID
            // 
            lblClienteID.AutoSize = true;
            lblClienteID.Font = new Font("Segoe UI", 11F);
            lblClienteID.ForeColor = SystemColors.ControlText;
            lblClienteID.Location = new Point(24, 71);
            lblClienteID.Name = "lblClienteID";
            lblClienteID.RightToLeft = RightToLeft.No;
            lblClienteID.Size = new Size(77, 20);
            lblClienteID.TabIndex = 1;
            lblClienteID.Text = "Cliente ID:";
            lblClienteID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormVehiculos
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            ClientSize = new Size(1222, 594);
            Controls.Add(panel1);
            Name = "FormVehiculos";
            Text = "FormVehiculos";
            panel1.ResumeLayout(false);
            pnldata.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            pnlRegistrarVehiculos.ResumeLayout(false);
            pnlGestionVehiculos2.ResumeLayout(false);
            pnlGestionVehiculos2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel pnlRegistrarVehiculos;
        private Panel pnlGestionVehiculos2;
        private TextBox textBox2;
        private Label lblColor;
        private TextBox textBox1;
        private Label lblPlaca;
        private Button btnLimpiar2;
        private Button btnEliminarVehiculo;
        private Button btnEditarVehiculo;
        private Button btnRegistrarVehiculo;
        private Label lblRegistrarVehiculos;
        private Label lblanio;
        private Label lblModelo;
        private Label lblMarca;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtApellido;
        private TextBox txtClienteID;
        private Label lblClienteID;
        private Panel pnldata;
        private DataGridView dgvVehiculos;
    }
}