namespace MecaControlRD.WinForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            btnRecordatorios = new Button();
            btnTrabajos = new Button();
            btnServicios = new Button();
            btnPagos = new Button();
            btnVehiculos = new Button();
            btnClientes = new Button();
            btnInicio1 = new Button();
            lblLogo = new Label();
            btnInicio = new Button();
            pnlContenido = new Panel();
            pnlActividadReciente = new Panel();
            dgvActividadReciente = new DataGridView();
            label1 = new Label();
            pnlCardPagos = new Panel();
            lblTotalPagos = new Label();
            lblCardPagos = new Label();
            pnlCardTrabajos = new Panel();
            lblTotalTrabajos = new Label();
            lblCardTrabajos = new Label();
            pnlCardVehiculos = new Panel();
            lblTotalVehiculos = new Label();
            lblVehiculos = new Label();
            pnlCardClientes = new Panel();
            lblTotalClientes = new Label();
            lblCardClientes = new Label();
            pnlEncabezado = new Panel();
            lblWelcome = new Label();
            lblTitulo = new Label();
            pnlMenu.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlActividadReciente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActividadReciente).BeginInit();
            pnlCardPagos.SuspendLayout();
            pnlCardTrabajos.SuspendLayout();
            pnlCardVehiculos.SuspendLayout();
            pnlCardClientes.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.SteelBlue;
            pnlMenu.Controls.Add(btnRecordatorios);
            pnlMenu.Controls.Add(btnTrabajos);
            pnlMenu.Controls.Add(btnServicios);
            pnlMenu.Controls.Add(btnPagos);
            pnlMenu.Controls.Add(btnVehiculos);
            pnlMenu.Controls.Add(btnClientes);
            pnlMenu.Controls.Add(btnInicio1);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 863);
            pnlMenu.TabIndex = 0;
            // 
            // btnRecordatorios
            // 
            btnRecordatorios.BackColor = Color.SteelBlue;
            btnRecordatorios.Dock = DockStyle.Top;
            btnRecordatorios.FlatStyle = FlatStyle.Flat;
            btnRecordatorios.Font = new Font("Segoe UI", 12F);
            btnRecordatorios.ForeColor = Color.White;
            btnRecordatorios.Location = new Point(0, 241);
            btnRecordatorios.Name = "btnRecordatorios";
            btnRecordatorios.Size = new Size(200, 35);
            btnRecordatorios.TabIndex = 21;
            btnRecordatorios.Text = "Recordatorios";
            btnRecordatorios.TextAlign = ContentAlignment.MiddleLeft;
            btnRecordatorios.UseVisualStyleBackColor = false;
            // 
            // btnTrabajos
            // 
            btnTrabajos.BackColor = Color.SteelBlue;
            btnTrabajos.Dock = DockStyle.Top;
            btnTrabajos.FlatStyle = FlatStyle.Flat;
            btnTrabajos.Font = new Font("Segoe UI", 12F);
            btnTrabajos.ForeColor = Color.White;
            btnTrabajos.Location = new Point(0, 206);
            btnTrabajos.Name = "btnTrabajos";
            btnTrabajos.Size = new Size(200, 35);
            btnTrabajos.TabIndex = 20;
            btnTrabajos.Text = "Trabajos";
            btnTrabajos.TextAlign = ContentAlignment.MiddleLeft;
            btnTrabajos.UseVisualStyleBackColor = false;
            btnTrabajos.Click += btnTrabajos_Click_1;
            // 
            // btnServicios
            // 
            btnServicios.BackColor = Color.SteelBlue;
            btnServicios.Dock = DockStyle.Top;
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.Font = new Font("Segoe UI", 12F);
            btnServicios.ForeColor = Color.White;
            btnServicios.Location = new Point(0, 171);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(200, 35);
            btnServicios.TabIndex = 19;
            btnServicios.Text = "Servicios";
            btnServicios.TextAlign = ContentAlignment.MiddleLeft;
            btnServicios.UseVisualStyleBackColor = false;
            btnServicios.Click += btnServicios_Click_1;
            // 
            // btnPagos
            // 
            btnPagos.BackColor = Color.SteelBlue;
            btnPagos.Dock = DockStyle.Top;
            btnPagos.FlatStyle = FlatStyle.Flat;
            btnPagos.Font = new Font("Segoe UI", 12F);
            btnPagos.ForeColor = Color.White;
            btnPagos.Location = new Point(0, 136);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(200, 35);
            btnPagos.TabIndex = 18;
            btnPagos.Text = "Pagos";
            btnPagos.TextAlign = ContentAlignment.MiddleLeft;
            btnPagos.UseVisualStyleBackColor = false;
            btnPagos.Click += btnPagos_Click;
            // 
            // btnVehiculos
            // 
            btnVehiculos.BackColor = Color.SteelBlue;
            btnVehiculos.Dock = DockStyle.Top;
            btnVehiculos.FlatStyle = FlatStyle.Flat;
            btnVehiculos.Font = new Font("Segoe UI", 12F);
            btnVehiculos.ForeColor = Color.White;
            btnVehiculos.Location = new Point(0, 101);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(200, 35);
            btnVehiculos.TabIndex = 14;
            btnVehiculos.Text = "Vehiculos";
            btnVehiculos.TextAlign = ContentAlignment.MiddleLeft;
            btnVehiculos.UseVisualStyleBackColor = false;
            btnVehiculos.Click += btnVehiculos_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.SteelBlue;
            btnClientes.Dock = DockStyle.Top;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 12F);
            btnClientes.ForeColor = Color.Transparent;
            btnClientes.Location = new Point(0, 66);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(200, 35);
            btnClientes.TabIndex = 13;
            btnClientes.Text = "Clientes";
            btnClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click_1;
            // 
            // btnInicio1
            // 
            btnInicio1.BackColor = Color.SteelBlue;
            btnInicio1.Dock = DockStyle.Top;
            btnInicio1.FlatStyle = FlatStyle.Flat;
            btnInicio1.Font = new Font("Segoe UI", 12F);
            btnInicio1.ForeColor = Color.Transparent;
            btnInicio1.Location = new Point(0, 31);
            btnInicio1.Name = "btnInicio1";
            btnInicio1.Size = new Size(200, 35);
            btnInicio1.TabIndex = 12;
            btnInicio1.Text = "Inicio";
            btnInicio1.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio1.UseVisualStyleBackColor = false;
            btnInicio1.Click += btnInicio1_Click;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(200, 31);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "MECA CONTROL RD";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.MidnightBlue;
            btnInicio.Dock = DockStyle.Fill;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(200, 0);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(1250, 863);
            btnInicio.TabIndex = 2;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            // 
            // pnlContenido
            // 
            pnlContenido.AutoScroll = true;
            pnlContenido.BackColor = Color.AliceBlue;
            pnlContenido.Controls.Add(pnlActividadReciente);
            pnlContenido.Controls.Add(pnlCardPagos);
            pnlContenido.Controls.Add(pnlCardTrabajos);
            pnlContenido.Controls.Add(pnlCardVehiculos);
            pnlContenido.Controls.Add(pnlCardClientes);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1250, 863);
            pnlContenido.TabIndex = 10;
            pnlContenido.Paint += pnlContenido_Paint;
            // 
            // pnlActividadReciente
            // 
            pnlActividadReciente.AutoScroll = true;
            pnlActividadReciente.BackColor = Color.White;
            pnlActividadReciente.Controls.Add(dgvActividadReciente);
            pnlActividadReciente.Controls.Add(label1);
            pnlActividadReciente.Location = new Point(24, 194);
            pnlActividadReciente.Name = "pnlActividadReciente";
            pnlActividadReciente.Padding = new Padding(8);
            pnlActividadReciente.Size = new Size(1198, 610);
            pnlActividadReciente.TabIndex = 4;
            // 
            // dgvActividadReciente
            // 
            dgvActividadReciente.AllowUserToAddRows = false;
            dgvActividadReciente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActividadReciente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActividadReciente.Location = new Point(13, 56);
            dgvActividadReciente.Name = "dgvActividadReciente";
            dgvActividadReciente.ReadOnly = true;
            dgvActividadReciente.RowHeadersVisible = false;
            dgvActividadReciente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActividadReciente.Size = new Size(153, 83);
            dgvActividadReciente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(21, 23);
            label1.Name = "label1";
            label1.Size = new Size(133, 20);
            label1.TabIndex = 0;
            label1.Text = "Actividad Reciente";
            // 
            // pnlCardPagos
            // 
            pnlCardPagos.BackColor = Color.White;
            pnlCardPagos.BorderStyle = BorderStyle.FixedSingle;
            pnlCardPagos.Controls.Add(lblTotalPagos);
            pnlCardPagos.Controls.Add(lblCardPagos);
            pnlCardPagos.Location = new Point(740, 112);
            pnlCardPagos.Name = "pnlCardPagos";
            pnlCardPagos.Size = new Size(188, 59);
            pnlCardPagos.TabIndex = 3;
            // 
            // lblTotalPagos
            // 
            lblTotalPagos.AutoSize = true;
            lblTotalPagos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPagos.Location = new Point(5, 32);
            lblTotalPagos.Name = "lblTotalPagos";
            lblTotalPagos.Size = new Size(19, 21);
            lblTotalPagos.TabIndex = 2;
            lblTotalPagos.Text = "0";
            // 
            // lblCardPagos
            // 
            lblCardPagos.AutoSize = true;
            lblCardPagos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardPagos.ForeColor = Color.MediumBlue;
            lblCardPagos.Location = new Point(5, 11);
            lblCardPagos.Name = "lblCardPagos";
            lblCardPagos.Size = new Size(56, 21);
            lblCardPagos.TabIndex = 1;
            lblCardPagos.Text = "Pagos";
            // 
            // pnlCardTrabajos
            // 
            pnlCardTrabajos.BackColor = Color.White;
            pnlCardTrabajos.BorderStyle = BorderStyle.FixedSingle;
            pnlCardTrabajos.Controls.Add(lblTotalTrabajos);
            pnlCardTrabajos.Controls.Add(lblCardTrabajos);
            pnlCardTrabajos.Location = new Point(515, 112);
            pnlCardTrabajos.Name = "pnlCardTrabajos";
            pnlCardTrabajos.Size = new Size(191, 59);
            pnlCardTrabajos.TabIndex = 2;
            // 
            // lblTotalTrabajos
            // 
            lblTotalTrabajos.AutoSize = true;
            lblTotalTrabajos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalTrabajos.Location = new Point(5, 37);
            lblTotalTrabajos.Name = "lblTotalTrabajos";
            lblTotalTrabajos.Size = new Size(19, 21);
            lblTotalTrabajos.TabIndex = 2;
            lblTotalTrabajos.Text = "0";
            // 
            // lblCardTrabajos
            // 
            lblCardTrabajos.AutoSize = true;
            lblCardTrabajos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardTrabajos.ForeColor = Color.MediumBlue;
            lblCardTrabajos.Location = new Point(5, 11);
            lblCardTrabajos.Name = "lblCardTrabajos";
            lblCardTrabajos.Size = new Size(74, 21);
            lblCardTrabajos.TabIndex = 1;
            lblCardTrabajos.Text = "Trabajos";
            // 
            // pnlCardVehiculos
            // 
            pnlCardVehiculos.BackColor = Color.White;
            pnlCardVehiculos.BorderStyle = BorderStyle.FixedSingle;
            pnlCardVehiculos.Controls.Add(lblTotalVehiculos);
            pnlCardVehiculos.Controls.Add(lblVehiculos);
            pnlCardVehiculos.Location = new Point(279, 112);
            pnlCardVehiculos.Name = "pnlCardVehiculos";
            pnlCardVehiculos.Size = new Size(200, 59);
            pnlCardVehiculos.TabIndex = 1;
            // 
            // lblTotalVehiculos
            // 
            lblTotalVehiculos.AutoSize = true;
            lblTotalVehiculos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalVehiculos.Location = new Point(8, 37);
            lblTotalVehiculos.Name = "lblTotalVehiculos";
            lblTotalVehiculos.Size = new Size(19, 21);
            lblTotalVehiculos.TabIndex = 2;
            lblTotalVehiculos.Text = "0";
            // 
            // lblVehiculos
            // 
            lblVehiculos.AutoSize = true;
            lblVehiculos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVehiculos.ForeColor = Color.MediumBlue;
            lblVehiculos.Location = new Point(5, 11);
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Size = new Size(84, 21);
            lblVehiculos.TabIndex = 1;
            lblVehiculos.Text = "Vehiculos";
            // 
            // pnlCardClientes
            // 
            pnlCardClientes.BackColor = Color.White;
            pnlCardClientes.BorderStyle = BorderStyle.FixedSingle;
            pnlCardClientes.Controls.Add(lblTotalClientes);
            pnlCardClientes.Controls.Add(lblCardClientes);
            pnlCardClientes.Location = new Point(58, 112);
            pnlCardClientes.Name = "pnlCardClientes";
            pnlCardClientes.Size = new Size(189, 59);
            pnlCardClientes.TabIndex = 0;
            // 
            // lblTotalClientes
            // 
            lblTotalClientes.AutoSize = true;
            lblTotalClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalClientes.Location = new Point(5, 37);
            lblTotalClientes.Name = "lblTotalClientes";
            lblTotalClientes.Size = new Size(19, 21);
            lblTotalClientes.TabIndex = 2;
            lblTotalClientes.Text = "0";
            // 
            // lblCardClientes
            // 
            lblCardClientes.AutoSize = true;
            lblCardClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardClientes.ForeColor = Color.MediumBlue;
            lblCardClientes.Location = new Point(5, 11);
            lblCardClientes.Name = "lblCardClientes";
            lblCardClientes.Size = new Size(71, 21);
            lblCardClientes.TabIndex = 1;
            lblCardClientes.Text = "Clientes";
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Anchor = AnchorStyles.Top;
            pnlEncabezado.BackColor = Color.White;
            pnlEncabezado.BorderStyle = BorderStyle.Fixed3D;
            pnlEncabezado.Controls.Add(lblWelcome);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Font = new Font("Segoe UI", 18F);
            pnlEncabezado.Location = new Point(430, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(790, 94);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13F);
            lblWelcome.ForeColor = SystemColors.ControlDarkDark;
            lblWelcome.Location = new Point(4, 52);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(243, 25);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Bienvenido a MecaControlRD";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(1, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(152, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Panel principal";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.Silver;
            ClientSize = new Size(1450, 863);
            Controls.Add(pnlEncabezado);
            Controls.Add(pnlContenido);
            Controls.Add(btnInicio);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1006, 651);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MecaControlRD - Sistema de Gestion";
            pnlMenu.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlActividadReciente.ResumeLayout(false);
            pnlActividadReciente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActividadReciente).EndInit();
            pnlCardPagos.ResumeLayout(false);
            pnlCardPagos.PerformLayout();
            pnlCardTrabajos.ResumeLayout(false);
            pnlCardTrabajos.PerformLayout();
            pnlCardVehiculos.ResumeLayout(false);
            pnlCardVehiculos.PerformLayout();
            pnlCardClientes.ResumeLayout(false);
            pnlCardClientes.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Button btnInicio;
        private Panel pnlContenido;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblLogo;
        private Label lblWelcome;
        private Panel pnlCardClientes;
        private Label lblCardClientes;
        private Panel pnlCardPagos;
        private Label lblTotalPagos;
        private Label lblCardPagos;
        private Panel pnlCardTrabajos;
        private Label lblTotalTrabajos;
        private Label lblCardTrabajos;
        private Panel pnlCardVehiculos;
        private Label lblTotalVehiculos;
        private Label lblVehiculos;
        private Label lblTotalClientes;
        private Button btnInicio1;
        private Button btnPagos;
        private Button btnVehiculos;
        private Button btnClientes;
        private Panel pnlActividadReciente;
        private DataGridView dgvActividadReciente;
        private Label label1;
        private Button btnRecordatorios;
        private Button btnTrabajos;
        private Button btnServicios;
    }
}
