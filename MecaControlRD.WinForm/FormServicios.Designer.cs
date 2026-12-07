namespace MecaControlRD.WinForm
{
    partial class FormServicios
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
            panel1 = new Panel();
            lblRegistrarServicios = new Label();
            txtTiempoEstimado = new TextBox();
            btnLimpiar = new Button();
            btnEliminarServicio = new Button();
            btnEditarServicio = new Button();
            btnRegistrarServicio = new Button();
            lblTiempoEstimado = new Label();
            txtPrecioBase = new TextBox();
            lblPrecioBase = new Label();
            lblNombreServicio = new Label();
            txtNombreServicio = new TextBox();
            pnldgvServicios = new Panel();
            dgvServicios = new DataGridView();
            label1 = new Label();
            pnlContenido4.SuspendLayout();
            panel1.SuspendLayout();
            pnldgvServicios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido4
            // 
            pnlContenido4.Controls.Add(label1);
            pnlContenido4.Controls.Add(panel1);
            pnlContenido4.Controls.Add(pnldgvServicios);
            pnlContenido4.Dock = DockStyle.Fill;
            pnlContenido4.Location = new Point(0, 0);
            pnlContenido4.Name = "pnlContenido4";
            pnlContenido4.Size = new Size(1125, 516);
            pnlContenido4.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblRegistrarServicios);
            panel1.Controls.Add(txtTiempoEstimado);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnEliminarServicio);
            panel1.Controls.Add(btnEditarServicio);
            panel1.Controls.Add(btnRegistrarServicio);
            panel1.Controls.Add(lblTiempoEstimado);
            panel1.Controls.Add(txtPrecioBase);
            panel1.Controls.Add(lblPrecioBase);
            panel1.Controls.Add(lblNombreServicio);
            panel1.Controls.Add(txtNombreServicio);
            panel1.Location = new Point(534, 35);
            panel1.Name = "panel1";
            panel1.Size = new Size(566, 370);
            panel1.TabIndex = 1;
            // 
            // lblRegistrarServicios
            // 
            lblRegistrarServicios.AutoSize = true;
            lblRegistrarServicios.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRegistrarServicios.ForeColor = Color.Goldenrod;
            lblRegistrarServicios.Location = new Point(27, 23);
            lblRegistrarServicios.Name = "lblRegistrarServicios";
            lblRegistrarServicios.Size = new Size(170, 25);
            lblRegistrarServicios.TabIndex = 28;
            lblRegistrarServicios.Text = "Registrar Servicios";
            // 
            // txtTiempoEstimado
            // 
            txtTiempoEstimado.Location = new Point(186, 217);
            txtTiempoEstimado.Name = "txtTiempoEstimado";
            txtTiempoEstimado.Size = new Size(150, 23);
            txtTiempoEstimado.TabIndex = 27;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.WhiteSmoke;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.Location = new Point(452, 296);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(97, 41);
            btnLimpiar.TabIndex = 26;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminarServicio
            // 
            btnEliminarServicio.BackColor = Color.RosyBrown;
            btnEliminarServicio.Cursor = Cursors.Hand;
            btnEliminarServicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarServicio.ForeColor = Color.Black;
            btnEliminarServicio.Location = new Point(306, 296);
            btnEliminarServicio.Name = "btnEliminarServicio";
            btnEliminarServicio.Size = new Size(97, 41);
            btnEliminarServicio.TabIndex = 25;
            btnEliminarServicio.Text = "Eliminar";
            btnEliminarServicio.UseVisualStyleBackColor = false;
            // 
            // btnEditarServicio
            // 
            btnEditarServicio.BackColor = Color.Moccasin;
            btnEditarServicio.Cursor = Cursors.Hand;
            btnEditarServicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarServicio.ForeColor = Color.Black;
            btnEditarServicio.Location = new Point(162, 296);
            btnEditarServicio.Name = "btnEditarServicio";
            btnEditarServicio.Size = new Size(97, 41);
            btnEditarServicio.TabIndex = 24;
            btnEditarServicio.Text = "Editar";
            btnEditarServicio.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarServicio
            // 
            btnRegistrarServicio.BackColor = Color.MediumAquamarine;
            btnRegistrarServicio.Cursor = Cursors.Hand;
            btnRegistrarServicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarServicio.ForeColor = Color.Black;
            btnRegistrarServicio.Location = new Point(27, 296);
            btnRegistrarServicio.Name = "btnRegistrarServicio";
            btnRegistrarServicio.Size = new Size(97, 41);
            btnRegistrarServicio.TabIndex = 23;
            btnRegistrarServicio.Text = "Registrar";
            btnRegistrarServicio.UseVisualStyleBackColor = false;
            // 
            // lblTiempoEstimado
            // 
            lblTiempoEstimado.AutoSize = true;
            lblTiempoEstimado.Font = new Font("Segoe UI", 11F);
            lblTiempoEstimado.ForeColor = SystemColors.ControlText;
            lblTiempoEstimado.Location = new Point(27, 220);
            lblTiempoEstimado.Name = "lblTiempoEstimado";
            lblTiempoEstimado.RightToLeft = RightToLeft.No;
            lblTiempoEstimado.Size = new Size(129, 20);
            lblTiempoEstimado.TabIndex = 21;
            lblTiempoEstimado.Text = "Tiempo Estimado:";
            lblTiempoEstimado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPrecioBase
            // 
            txtPrecioBase.Location = new Point(186, 140);
            txtPrecioBase.Name = "txtPrecioBase";
            txtPrecioBase.Size = new Size(150, 23);
            txtPrecioBase.TabIndex = 20;
            // 
            // lblPrecioBase
            // 
            lblPrecioBase.AutoSize = true;
            lblPrecioBase.Font = new Font("Segoe UI", 11F);
            lblPrecioBase.ForeColor = SystemColors.ControlText;
            lblPrecioBase.Location = new Point(27, 143);
            lblPrecioBase.Name = "lblPrecioBase";
            lblPrecioBase.RightToLeft = RightToLeft.No;
            lblPrecioBase.Size = new Size(100, 20);
            lblPrecioBase.TabIndex = 19;
            lblPrecioBase.Text = "Precio base $:";
            lblPrecioBase.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombreServicio
            // 
            lblNombreServicio.AutoSize = true;
            lblNombreServicio.Font = new Font("Segoe UI", 11F);
            lblNombreServicio.ForeColor = SystemColors.ControlText;
            lblNombreServicio.Location = new Point(27, 81);
            lblNombreServicio.Name = "lblNombreServicio";
            lblNombreServicio.RightToLeft = RightToLeft.No;
            lblNombreServicio.Size = new Size(146, 20);
            lblNombreServicio.TabIndex = 17;
            lblNombreServicio.Text = "Nombre del servicio:";
            lblNombreServicio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombreServicio
            // 
            txtNombreServicio.Location = new Point(186, 82);
            txtNombreServicio.Name = "txtNombreServicio";
            txtNombreServicio.Size = new Size(150, 23);
            txtNombreServicio.TabIndex = 18;
            // 
            // pnldgvServicios
            // 
            pnldgvServicios.Controls.Add(dgvServicios);
            pnldgvServicios.Location = new Point(36, 35);
            pnldgvServicios.Name = "pnldgvServicios";
            pnldgvServicios.Size = new Size(461, 419);
            pnldgvServicios.TabIndex = 0;
            // 
            // dgvServicios
            // 
            dgvServicios.BackgroundColor = Color.White;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Dock = DockStyle.Fill;
            dgvServicios.Location = new Point(0, 0);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.Size = new Size(461, 419);
            dgvServicios.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(863, 16);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // FormServicios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 516);
            Controls.Add(pnlContenido4);
            Name = "FormServicios";
            Text = "FormServicios";
            pnlContenido4.ResumeLayout(false);
            pnlContenido4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnldgvServicios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido4;
        private Panel pnldgvServicios;
        private DataGridView dgvServicios;
        private Panel panel1;
        private Button btnLimpiar;
        private Button btnEliminarServicio;
        private Button btnEditarServicio;
        private Button btnRegistrarServicio;
        private Label lblTiempoEstimado;
        private TextBox txtPrecioBase;
        private Label lblPrecioBase;
        private Label lblNombreServicio;
        private TextBox txtNombreServicio;
        private TextBox txtTiempoEstimado;
        private Label lblRegistrarServicios;
        private Label label1;
    }
}