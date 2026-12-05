namespace MecaControlRD.WinForm
{
    partial class Pagos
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
            pnlContenido3 = new Panel();
            panel1 = new Panel();
            label2 = new Label();
            txtMonto = new TextBox();
            lblMonto = new Label();
            lblTrabajoID = new Label();
            txtTrabajoID = new TextBox();
            pnldvgPagos = new Panel();
            dgvPagos = new DataGridView();
            dateTimePicker1 = new DateTimePicker();
            btnLimpiar = new Button();
            btnEliminarPago = new Button();
            btnEditarPago = new Button();
            btnRegistrarPago = new Button();
            pnlContenido3.SuspendLayout();
            panel1.SuspendLayout();
            pnldvgPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido3
            // 
            pnlContenido3.Controls.Add(panel1);
            pnlContenido3.Controls.Add(pnldvgPagos);
            pnlContenido3.Dock = DockStyle.Fill;
            pnlContenido3.Location = new Point(0, 0);
            pnlContenido3.Name = "pnlContenido3";
            pnlContenido3.Size = new Size(1235, 584);
            pnlContenido3.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnEliminarPago);
            panel1.Controls.Add(btnEditarPago);
            panel1.Controls.Add(btnRegistrarPago);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtMonto);
            panel1.Controls.Add(lblMonto);
            panel1.Controls.Add(lblTrabajoID);
            panel1.Controls.Add(txtTrabajoID);
            panel1.Location = new Point(660, 39);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 366);
            panel1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(14, 178);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(108, 20);
            label2.TabIndex = 7;
            label2.Text = "Fecha de Pago:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(131, 102);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(150, 23);
            txtMonto.TabIndex = 6;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 11F);
            lblMonto.ForeColor = SystemColors.ControlText;
            lblMonto.Location = new Point(14, 101);
            lblMonto.Name = "lblMonto";
            lblMonto.RightToLeft = RightToLeft.No;
            lblMonto.Size = new Size(68, 20);
            lblMonto.TabIndex = 5;
            lblMonto.Text = "Monto $:";
            lblMonto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTrabajoID
            // 
            lblTrabajoID.AutoSize = true;
            lblTrabajoID.Font = new Font("Segoe UI", 11F);
            lblTrabajoID.ForeColor = SystemColors.ControlText;
            lblTrabajoID.Location = new Point(14, 39);
            lblTrabajoID.Name = "lblTrabajoID";
            lblTrabajoID.RightToLeft = RightToLeft.No;
            lblTrabajoID.Size = new Size(81, 20);
            lblTrabajoID.TabIndex = 3;
            lblTrabajoID.Text = "Trabajo ID:";
            lblTrabajoID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTrabajoID
            // 
            txtTrabajoID.Location = new Point(131, 40);
            txtTrabajoID.Name = "txtTrabajoID";
            txtTrabajoID.Size = new Size(150, 23);
            txtTrabajoID.TabIndex = 4;
            // 
            // pnldvgPagos
            // 
            pnldvgPagos.Controls.Add(dgvPagos);
            pnldvgPagos.Location = new Point(26, 39);
            pnldvgPagos.Name = "pnldvgPagos";
            pnldvgPagos.Size = new Size(614, 459);
            pnldvgPagos.TabIndex = 0;
            // 
            // dgvPagos
            // 
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Dock = DockStyle.Fill;
            dgvPagos.Location = new Point(0, 0);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(614, 459);
            dgvPagos.TabIndex = 0;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(131, 178);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(221, 23);
            dateTimePicker1.TabIndex = 9;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.WhiteSmoke;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.Location = new Point(439, 254);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(97, 41);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminarPago
            // 
            btnEliminarPago.BackColor = Color.RosyBrown;
            btnEliminarPago.Cursor = Cursors.Hand;
            btnEliminarPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarPago.ForeColor = Color.Black;
            btnEliminarPago.Location = new Point(293, 254);
            btnEliminarPago.Name = "btnEliminarPago";
            btnEliminarPago.Size = new Size(97, 41);
            btnEliminarPago.TabIndex = 15;
            btnEliminarPago.Text = "Eliminar";
            btnEliminarPago.UseVisualStyleBackColor = false;
            // 
            // btnEditarPago
            // 
            btnEditarPago.BackColor = Color.Moccasin;
            btnEditarPago.Cursor = Cursors.Hand;
            btnEditarPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarPago.ForeColor = Color.Black;
            btnEditarPago.Location = new Point(149, 254);
            btnEditarPago.Name = "btnEditarPago";
            btnEditarPago.Size = new Size(97, 41);
            btnEditarPago.TabIndex = 14;
            btnEditarPago.Text = "Editar";
            btnEditarPago.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.BackColor = Color.MediumAquamarine;
            btnRegistrarPago.Cursor = Cursors.Hand;
            btnRegistrarPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarPago.ForeColor = Color.Black;
            btnRegistrarPago.Location = new Point(14, 254);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(97, 41);
            btnRegistrarPago.TabIndex = 13;
            btnRegistrarPago.Text = "Registrar";
            btnRegistrarPago.UseVisualStyleBackColor = false;
            // 
            // Pagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1235, 584);
            Controls.Add(pnlContenido3);
            Name = "Pagos";
            Text = "Pagos";
            pnlContenido3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnldvgPagos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido3;
        private Panel pnldvgPagos;
        private DataGridView dgvPagos;
        private Panel panel1;
        private Label lblTrabajoID;
        private TextBox txtTrabajoID;
        private Label label2;
        private TextBox txtMonto;
        private Label lblMonto;
        private DateTimePicker dateTimePicker1;
        private Button btnLimpiar;
        private Button btnEliminarPago;
        private Button btnEditarPago;
        private Button btnRegistrarPago;
    }
}