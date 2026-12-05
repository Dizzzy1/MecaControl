namespace FormClientes
{
    partial class FrmClientes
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
            lblTituloClientes = new Label();
            txtBuscar = new TextBox();
            btnNuevoCliente = new Button();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblTituloClientes
            // 
            lblTituloClientes.AutoSize = true;
            lblTituloClientes.Location = new Point(12, 25);
            lblTituloClientes.Name = "lblTituloClientes";
            lblTituloClientes.Size = new Size(38, 15);
            lblTituloClientes.TabIndex = 0;
            lblTituloClientes.Text = "label1";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(12, 71);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(216, 23);
            txtBuscar.TabIndex = 1;
            // 
            // btnNuevoCliente
            // 
            btnNuevoCliente.Location = new Point(252, 72);
            btnNuevoCliente.Name = "btnNuevoCliente";
            btnNuevoCliente.Size = new Size(75, 22);
            btnNuevoCliente.TabIndex = 2;
            btnNuevoCliente.Text = "button1";
            btnNuevoCliente.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(44, 142);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(591, 182);
            dgvClientes.TabIndex = 3;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(940, 588);
            Controls.Add(dgvClientes);
            Controls.Add(btnNuevoCliente);
            Controls.Add(txtBuscar);
            Controls.Add(lblTituloClientes);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmClientes";
            Text = "Gestion de Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloClientes;
        private TextBox txtBuscar;
        private Button btnNuevoCliente;
        private DataGridView dgvClientes;
    }
}
