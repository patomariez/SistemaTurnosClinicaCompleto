namespace SistemaGestionTurnosClinica
{
    partial class FormModificarEmpresaObraSocial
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
            dgvEmpresas = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnVolver = new Button();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).BeginInit();
            SuspendLayout();
            // 
            // dgvEmpresas
            // 
            dgvEmpresas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpresas.Columns.AddRange(new DataGridViewColumn[] { Column4, Column1 });
            dgvEmpresas.Location = new Point(37, 32);
            dgvEmpresas.Name = "dgvEmpresas";
            dgvEmpresas.RowHeadersWidth = 51;
            dgvEmpresas.Size = new Size(490, 188);
            dgvEmpresas.TabIndex = 33;
            dgvEmpresas.CellClick += dgvEmpresas_CellClick;
            // 
            // Column4
            // 
            Column4.HeaderText = "Nombre";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Estado";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 180, 216);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(415, 265);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(107, 37);
            btnGuardar.TabIndex = 23;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(126, 239);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(246, 27);
            txtNombre.TabIndex = 22;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(42, 242);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 21;
            lblNombre.Text = "Nombre:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(415, 308);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(107, 35);
            btnVolver.TabIndex = 19;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(55, 297);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(58, 20);
            lblEstado.TabIndex = 34;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(126, 294);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(169, 28);
            cmbEstado.TabIndex = 35;
            // 
            // FormModificarEmpresaObraSocial
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(543, 367);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(dgvEmpresas);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnVolver);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "FormModificarEmpresaObraSocial";
            Text = "Modificar Empresa de ObraSocial";
            Load += FormModificarEmpresaObraSocial_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvEmpresas;
        private Button btnGuardar;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnVolver;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column1;
    }
}