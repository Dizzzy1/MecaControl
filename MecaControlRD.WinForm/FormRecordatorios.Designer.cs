namespace MecaControlRD.WinForm
{
    partial class FormRecordatorios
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
            pnlContenido6 = new Panel();
            panel1 = new Panel();
            lblRegistrarRecordatorios = new Label();
            btnLimpiar = new Button();
            btnEliminarRecordatorio = new Button();
            btnEditarRecordatorio = new Button();
            btnRegistrarRecordatorio = new Button();
            dtpFechaEnvio = new DateTimePicker();
            lblFechaEnvio = new Label();
            lblTrabajoID = new Label();
            txtTrabajoID = new TextBox();
            pnldgvRecordatorios = new Panel();
            dgvRecordatorios = new DataGridView();
            pnlContenido6.SuspendLayout();
            panel1.SuspendLayout();
            pnldgvRecordatorios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecordatorios).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido6
            // 
            pnlContenido6.Controls.Add(panel1);
            pnlContenido6.Controls.Add(pnldgvRecordatorios);
            pnlContenido6.Dock = DockStyle.Fill;
            pnlContenido6.Location = new Point(0, 0);
            pnlContenido6.Name = "pnlContenido6";
            pnlContenido6.Size = new Size(1086, 610);
            pnlContenido6.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblRegistrarRecordatorios);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnEliminarRecordatorio);
            panel1.Controls.Add(btnEditarRecordatorio);
            panel1.Controls.Add(btnRegistrarRecordatorio);
            panel1.Controls.Add(dtpFechaEnvio);
            panel1.Controls.Add(lblFechaEnvio);
            panel1.Controls.Add(lblTrabajoID);
            panel1.Controls.Add(txtTrabajoID);
            panel1.Location = new Point(511, 42);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 299);
            panel1.TabIndex = 6;
            // 
            // lblRegistrarRecordatorios
            // 
            lblRegistrarRecordatorios.AutoSize = true;
            lblRegistrarRecordatorios.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRegistrarRecordatorios.ForeColor = Color.ForestGreen;
            lblRegistrarRecordatorios.Location = new Point(21, 17);
            lblRegistrarRecordatorios.Name = "lblRegistrarRecordatorios";
            lblRegistrarRecordatorios.Size = new Size(213, 25);
            lblRegistrarRecordatorios.TabIndex = 17;
            lblRegistrarRecordatorios.Text = "Registrar Recordatorios";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.WhiteSmoke;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.Location = new Point(444, 211);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(97, 41);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminarRecordatorio
            // 
            btnEliminarRecordatorio.BackColor = Color.RosyBrown;
            btnEliminarRecordatorio.Cursor = Cursors.Hand;
            btnEliminarRecordatorio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminarRecordatorio.ForeColor = Color.Black;
            btnEliminarRecordatorio.Location = new Point(298, 211);
            btnEliminarRecordatorio.Name = "btnEliminarRecordatorio";
            btnEliminarRecordatorio.Size = new Size(97, 41);
            btnEliminarRecordatorio.TabIndex = 15;
            btnEliminarRecordatorio.Text = "Eliminar";
            btnEliminarRecordatorio.UseVisualStyleBackColor = false;
            // 
            // btnEditarRecordatorio
            // 
            btnEditarRecordatorio.BackColor = Color.Moccasin;
            btnEditarRecordatorio.Cursor = Cursors.Hand;
            btnEditarRecordatorio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarRecordatorio.ForeColor = Color.Black;
            btnEditarRecordatorio.Location = new Point(154, 211);
            btnEditarRecordatorio.Name = "btnEditarRecordatorio";
            btnEditarRecordatorio.Size = new Size(97, 41);
            btnEditarRecordatorio.TabIndex = 14;
            btnEditarRecordatorio.Text = "Editar";
            btnEditarRecordatorio.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarRecordatorio
            // 
            btnRegistrarRecordatorio.BackColor = Color.MediumAquamarine;
            btnRegistrarRecordatorio.Cursor = Cursors.Hand;
            btnRegistrarRecordatorio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarRecordatorio.ForeColor = Color.Black;
            btnRegistrarRecordatorio.Location = new Point(19, 211);
            btnRegistrarRecordatorio.Name = "btnRegistrarRecordatorio";
            btnRegistrarRecordatorio.Size = new Size(97, 41);
            btnRegistrarRecordatorio.TabIndex = 13;
            btnRegistrarRecordatorio.Text = "Registrar";
            btnRegistrarRecordatorio.UseVisualStyleBackColor = false;
            // 
            // dtpFechaEnvio
            // 
            dtpFechaEnvio.Location = new Point(154, 146);
            dtpFechaEnvio.Name = "dtpFechaEnvio";
            dtpFechaEnvio.Size = new Size(221, 23);
            dtpFechaEnvio.TabIndex = 9;
            // 
            // lblFechaEnvio
            // 
            lblFechaEnvio.AutoSize = true;
            lblFechaEnvio.Font = new Font("Segoe UI", 11F);
            lblFechaEnvio.ForeColor = SystemColors.ControlText;
            lblFechaEnvio.Location = new Point(21, 146);
            lblFechaEnvio.Name = "lblFechaEnvio";
            lblFechaEnvio.RightToLeft = RightToLeft.No;
            lblFechaEnvio.Size = new Size(111, 20);
            lblFechaEnvio.TabIndex = 7;
            lblFechaEnvio.Text = "Fecha de envio:";
            lblFechaEnvio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTrabajoID
            // 
            lblTrabajoID.AutoSize = true;
            lblTrabajoID.Font = new Font("Segoe UI", 11F);
            lblTrabajoID.ForeColor = SystemColors.ControlText;
            lblTrabajoID.Location = new Point(21, 78);
            lblTrabajoID.Name = "lblTrabajoID";
            lblTrabajoID.RightToLeft = RightToLeft.No;
            lblTrabajoID.Size = new Size(81, 20);
            lblTrabajoID.TabIndex = 3;
            lblTrabajoID.Text = "Trabajo ID:";
            lblTrabajoID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTrabajoID
            // 
            txtTrabajoID.Location = new Point(154, 79);
            txtTrabajoID.Name = "txtTrabajoID";
            txtTrabajoID.Size = new Size(150, 23);
            txtTrabajoID.TabIndex = 4;
            // 
            // pnldgvRecordatorios
            // 
            pnldgvRecordatorios.BackColor = Color.White;
            pnldgvRecordatorios.Controls.Add(dgvRecordatorios);
            pnldgvRecordatorios.Location = new Point(12, 42);
            pnldgvRecordatorios.Name = "pnldgvRecordatorios";
            pnldgvRecordatorios.Size = new Size(447, 394);
            pnldgvRecordatorios.TabIndex = 0;
            // 
            // dgvRecordatorios
            // 
            dgvRecordatorios.BackgroundColor = Color.White;
            dgvRecordatorios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecordatorios.Dock = DockStyle.Fill;
            dgvRecordatorios.Location = new Point(0, 0);
            dgvRecordatorios.Name = "dgvRecordatorios";
            dgvRecordatorios.Size = new Size(447, 394);
            dgvRecordatorios.TabIndex = 0;
            // 
            // FormRecordatorios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 610);
            Controls.Add(pnlContenido6);
            Name = "FormRecordatorios";
            Text = "Recordatoios";
            pnlContenido6.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnldgvRecordatorios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecordatorios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenido6;
        private Panel pnldgvRecordatorios;
        private DataGridView dgvRecordatorios;
        private Panel panel1;
        private Label lblRegistrarRecordatorios;
        private Button btnLimpiar;
        private Button btnEliminarRecordatorio;
        private Button btnEditarRecordatorio;
        private Button btnRegistrarRecordatorio;
        private DateTimePicker dtpFechaEnvio;
        private Label lblFechaEnvio;
        private Label lblTrabajoID;
        private TextBox txtTrabajoID;
    }
}