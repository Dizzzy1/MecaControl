namespace MecaControlRD.WinForm
{
    partial class FormTrabajos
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
            pnlContenido4 = new Panel();
            pnlRegistrarTrabajos = new Panel();
            pnlGestionVehiculos2 = new Panel();
            label1 = new Label();
            cmbEstado = new ComboBox();
            cmbServicio = new ComboBox();
            cmbVehiculo = new ComboBox();
            txtTotal = new TextBox();
            lblTotal = new Label();
            txtCostoRepuestos = new TextBox();
            lblCostoRepuestos = new Label();
            dtpFechaSalida = new DateTimePicker();
            lblFechaSalida = new Label();
            dtpFechaIngreso = new DateTimePicker();
            txtCostoManoObra = new TextBox();
            lblCostoManoObra = new Label();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            btnLimpiar5 = new Button();
            btnEliminarTrabajo = new Button();
            btnEditarTrabajo = new Button();
            btnRegistrarTrabajo = new Button();
            lblRegistrarTrabajos = new Label();
            lblFechaIngreso = new Label();
            lblServicio = new Label();
            lblVehiculo = new Label();
            pnldgvTrabajos = new Panel();
            dgvTrabajos = new DataGridView();
            pnlContenido4.SuspendLayout();
            pnlRegistrarTrabajos.SuspendLayout();
            pnlGestionVehiculos2.SuspendLayout();
            pnldgvTrabajos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrabajos).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido4
            // 
            pnlContenido4.AutoScroll = true;
            pnlContenido4.Controls.Add(pnlRegistrarTrabajos);
            pnlContenido4.Controls.Add(pnldgvTrabajos);
            pnlContenido4.Dock = DockStyle.Fill;
            pnlContenido4.Location = new Point(0, 0);
            pnlContenido4.Name = "pnlContenido4";
            pnlContenido4.Size = new Size(1121, 1160);
            pnlContenido4.TabIndex = 0;
            // 
            // pnlRegistrarTrabajos
            // 
            pnlRegistrarTrabajos.Controls.Add(pnlGestionVehiculos2);
            pnlRegistrarTrabajos.Location = new Point(21, 34);
            pnlRegistrarTrabajos.Name = "pnlRegistrarTrabajos";
            pnlRegistrarTrabajos.Size = new Size(923, 491);
            pnlRegistrarTrabajos.TabIndex = 1;
            // 
            // pnlGestionVehiculos2
            // 
            pnlGestionVehiculos2.AutoScroll = true;
            pnlGestionVehiculos2.BackColor = Color.White;
            pnlGestionVehiculos2.Controls.Add(label1);
            pnlGestionVehiculos2.Controls.Add(cmbEstado);
            pnlGestionVehiculos2.Controls.Add(cmbServicio);
            pnlGestionVehiculos2.Controls.Add(cmbVehiculo);
            pnlGestionVehiculos2.Controls.Add(txtTotal);
            pnlGestionVehiculos2.Controls.Add(lblTotal);
            pnlGestionVehiculos2.Controls.Add(txtCostoRepuestos);
            pnlGestionVehiculos2.Controls.Add(lblCostoRepuestos);
            pnlGestionVehiculos2.Controls.Add(dtpFechaSalida);
            pnlGestionVehiculos2.Controls.Add(lblFechaSalida);
            pnlGestionVehiculos2.Controls.Add(dtpFechaIngreso);
            pnlGestionVehiculos2.Controls.Add(txtCostoManoObra);
            pnlGestionVehiculos2.Controls.Add(lblCostoManoObra);
            pnlGestionVehiculos2.Controls.Add(txtDescripcion);
            pnlGestionVehiculos2.Controls.Add(lblDescripcion);
            pnlGestionVehiculos2.Controls.Add(btnLimpiar5);
            pnlGestionVehiculos2.Controls.Add(btnEliminarTrabajo);
            pnlGestionVehiculos2.Controls.Add(btnEditarTrabajo);
            pnlGestionVehiculos2.Controls.Add(btnRegistrarTrabajo);
            pnlGestionVehiculos2.Controls.Add(lblRegistrarTrabajos);
            pnlGestionVehiculos2.Controls.Add(lblFechaIngreso);
            pnlGestionVehiculos2.Controls.Add(lblServicio);
            pnlGestionVehiculos2.Controls.Add(lblVehiculo);
            pnlGestionVehiculos2.Dock = DockStyle.Fill;
            pnlGestionVehiculos2.Location = new Point(0, 0);
            pnlGestionVehiculos2.Name = "pnlGestionVehiculos2";
            pnlGestionVehiculos2.Size = new Size(923, 491);
            pnlGestionVehiculos2.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(35, 379);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 27;
            label1.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(98, 380);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 26;
            // 
            // cmbServicio
            // 
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(154, 127);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(185, 23);
            cmbServicio.TabIndex = 25;
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.Location = new Point(154, 72);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(185, 23);
            cmbVehiculo.TabIndex = 24;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(688, 307);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(114, 23);
            txtTotal.TabIndex = 23;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F);
            lblTotal.Location = new Point(637, 310);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 22;
            lblTotal.Text = "Total:";
            // 
            // txtCostoRepuestos
            // 
            txtCostoRepuestos.Location = new Point(464, 311);
            txtCostoRepuestos.Name = "txtCostoRepuestos";
            txtCostoRepuestos.Size = new Size(114, 23);
            txtCostoRepuestos.TabIndex = 21;
            // 
            // lblCostoRepuestos
            // 
            lblCostoRepuestos.AutoSize = true;
            lblCostoRepuestos.Font = new Font("Segoe UI", 11F);
            lblCostoRepuestos.Location = new Point(340, 314);
            lblCostoRepuestos.Name = "lblCostoRepuestos";
            lblCostoRepuestos.Size = new Size(118, 20);
            lblCostoRepuestos.TabIndex = 20;
            lblCostoRepuestos.Text = "Costo repuestos:";
            // 
            // dtpFechaSalida
            // 
            dtpFechaSalida.Location = new Point(566, 184);
            dtpFechaSalida.Name = "dtpFechaSalida";
            dtpFechaSalida.Size = new Size(236, 23);
            dtpFechaSalida.TabIndex = 19;
            // 
            // lblFechaSalida
            // 
            lblFechaSalida.AutoSize = true;
            lblFechaSalida.Font = new Font("Segoe UI", 11F);
            lblFechaSalida.Location = new Point(447, 186);
            lblFechaSalida.Name = "lblFechaSalida";
            lblFechaSalida.Size = new Size(95, 20);
            lblFechaSalida.TabIndex = 18;
            lblFechaSalida.Text = "Fecha Salida:";
            // 
            // dtpFechaIngreso
            // 
            dtpFechaIngreso.Location = new Point(154, 184);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(231, 23);
            dtpFechaIngreso.TabIndex = 17;
            // 
            // txtCostoManoObra
            // 
            txtCostoManoObra.Location = new Point(190, 311);
            txtCostoManoObra.Name = "txtCostoManoObra";
            txtCostoManoObra.Size = new Size(114, 23);
            txtCostoManoObra.TabIndex = 16;
            // 
            // lblCostoManoObra
            // 
            lblCostoManoObra.AutoSize = true;
            lblCostoManoObra.Font = new Font("Segoe UI", 11F);
            lblCostoManoObra.Location = new Point(35, 314);
            lblCostoManoObra.Name = "lblCostoManoObra";
            lblCostoManoObra.Size = new Size(148, 20);
            lblCostoManoObra.TabIndex = 15;
            lblCostoManoObra.Text = "Costo mano de obra:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(154, 250);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(314, 23);
            txtDescripcion.TabIndex = 14;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 11F);
            lblDescripcion.Location = new Point(35, 253);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 13;
            lblDescripcion.Text = "Descripcion:";
            // 
            // btnLimpiar5
            // 
            btnLimpiar5.BackColor = Color.WhiteSmoke;
            btnLimpiar5.Cursor = Cursors.Hand;
            btnLimpiar5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar5.Location = new Point(704, 405);
            btnLimpiar5.Name = "btnLimpiar5";
            btnLimpiar5.Size = new Size(104, 49);
            btnLimpiar5.TabIndex = 12;
            btnLimpiar5.Text = "Limpiar";
            btnLimpiar5.UseVisualStyleBackColor = false;
            // 
            // btnEliminarTrabajo
            // 
            btnEliminarTrabajo.BackColor = Color.RosyBrown;
            btnEliminarTrabajo.Cursor = Cursors.Hand;
            btnEliminarTrabajo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarTrabajo.ForeColor = Color.Black;
            btnEliminarTrabajo.Location = new Point(551, 405);
            btnEliminarTrabajo.Name = "btnEliminarTrabajo";
            btnEliminarTrabajo.Size = new Size(104, 49);
            btnEliminarTrabajo.TabIndex = 11;
            btnEliminarTrabajo.Text = "Eliminar";
            btnEliminarTrabajo.UseVisualStyleBackColor = false;
            // 
            // btnEditarTrabajo
            // 
            btnEditarTrabajo.BackColor = Color.Moccasin;
            btnEditarTrabajo.Cursor = Cursors.Hand;
            btnEditarTrabajo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarTrabajo.ForeColor = Color.Black;
            btnEditarTrabajo.Location = new Point(397, 405);
            btnEditarTrabajo.Name = "btnEditarTrabajo";
            btnEditarTrabajo.Size = new Size(104, 49);
            btnEditarTrabajo.TabIndex = 10;
            btnEditarTrabajo.Text = "Editar";
            btnEditarTrabajo.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarTrabajo
            // 
            btnRegistrarTrabajo.BackColor = Color.MediumAquamarine;
            btnRegistrarTrabajo.Cursor = Cursors.Hand;
            btnRegistrarTrabajo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarTrabajo.ForeColor = Color.Black;
            btnRegistrarTrabajo.Location = new Point(251, 405);
            btnRegistrarTrabajo.Name = "btnRegistrarTrabajo";
            btnRegistrarTrabajo.Size = new Size(104, 49);
            btnRegistrarTrabajo.TabIndex = 9;
            btnRegistrarTrabajo.Text = "Registrar";
            btnRegistrarTrabajo.UseVisualStyleBackColor = false;
            // 
            // lblRegistrarTrabajos
            // 
            lblRegistrarTrabajos.AccessibleDescription = "";
            lblRegistrarTrabajos.AutoSize = true;
            lblRegistrarTrabajos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRegistrarTrabajos.ForeColor = Color.Indigo;
            lblRegistrarTrabajos.Location = new Point(17, 15);
            lblRegistrarTrabajos.Name = "lblRegistrarTrabajos";
            lblRegistrarTrabajos.Size = new Size(166, 25);
            lblRegistrarTrabajos.TabIndex = 0;
            lblRegistrarTrabajos.Text = "Registrar Trabajos";
            // 
            // lblFechaIngreso
            // 
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Font = new Font("Segoe UI", 11F);
            lblFechaIngreso.Location = new Point(35, 187);
            lblFechaIngreso.Name = "lblFechaIngreso";
            lblFechaIngreso.Size = new Size(103, 20);
            lblFechaIngreso.TabIndex = 7;
            lblFechaIngreso.Text = "Fecha Ingreso:";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Font = new Font("Segoe UI", 11F);
            lblServicio.Location = new Point(35, 126);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(64, 20);
            lblServicio.TabIndex = 6;
            lblServicio.Text = "Servicio:";
            // 
            // lblVehiculo
            // 
            lblVehiculo.AutoSize = true;
            lblVehiculo.Font = new Font("Segoe UI", 11F);
            lblVehiculo.ForeColor = SystemColors.ControlText;
            lblVehiculo.Location = new Point(35, 71);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.RightToLeft = RightToLeft.No;
            lblVehiculo.Size = new Size(68, 20);
            lblVehiculo.TabIndex = 1;
            lblVehiculo.Text = "Vehiculo:";
            lblVehiculo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnldgvTrabajos
            // 
            pnldgvTrabajos.Controls.Add(dgvTrabajos);
            pnldgvTrabajos.Location = new Point(21, 570);
            pnldgvTrabajos.Name = "pnldgvTrabajos";
            pnldgvTrabajos.Size = new Size(1050, 421);
            pnldgvTrabajos.TabIndex = 0;
            // 
            // dgvTrabajos
            // 
            dgvTrabajos.BackgroundColor = Color.White;
            dgvTrabajos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrabajos.Dock = DockStyle.Fill;
            dgvTrabajos.Location = new Point(0, 0);
            dgvTrabajos.Name = "dgvTrabajos";
            dgvTrabajos.Size = new Size(1050, 421);
            dgvTrabajos.TabIndex = 0;
            // 
            // FormTrabajos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1121, 1160);
            Controls.Add(pnlContenido4);
            Name = "FormTrabajos";
            Text = "FormTrabajos";
            pnlContenido4.ResumeLayout(false);
            pnlRegistrarTrabajos.ResumeLayout(false);
            pnlGestionVehiculos2.ResumeLayout(false);
            pnlGestionVehiculos2.PerformLayout();
            pnldgvTrabajos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrabajos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido4;
        private Panel pnldgvTrabajos;
        private DataGridView dgvTrabajos;
        private Panel pnlRegistrarTrabajos;
        private Panel pnlGestionVehiculos2;
        private TextBox txtCostoManoObra;
        private Label lblCostoManoObra;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Button btnLimpiar5;
        private Button btnEliminarTrabajo;
        private Button btnEditarTrabajo;
        private Button btnRegistrarTrabajo;
        private Label lblRegistrarTrabajos;
        private Label lblFechaIngreso;
        private Label lblServicio;
        private TextBox txtVehiculoID;
        private Label lblVehiculo;
        private DateTimePicker dtpFechaIngreso;
        private DateTimePicker dtpFechaSalida;
        private Label lblFechaSalida;
        private TextBox txtCostoRepuestos;
        private Label lblCostoRepuestos;
        private TextBox txtTotal;
        private Label lblTotal;
        private ComboBox cmbVehiculo;
        private Label label1;
        private ComboBox cmbEstado;
        private ComboBox cmbServicio;
    }
}