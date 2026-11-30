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
            EmpresaId = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).BeginInit();
            SuspendLayout();
            // 
            // dgvEmpresas
            // 
            dgvEmpresas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpresas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpresas.Columns.AddRange(new DataGridViewColumn[] { Column4, EmpresaId });
            dgvEmpresas.Location = new Point(2, 12);
            dgvEmpresas.Name = "dgvEmpresas";
            dgvEmpresas.RowHeadersWidth = 51;
            dgvEmpresas.Size = new Size(490, 188);
            dgvEmpresas.TabIndex = 33;
            dgvEmpresas.CellClick += dgvEmpresas_CellClick;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Nombre";
            Column4.HeaderText = "Nombre";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // EmpresaId
            // 
            EmpresaId.DataPropertyName = "EmpresaId";
            EmpresaId.HeaderText = "EmpresaId";
            EmpresaId.MinimumWidth = 6;
            EmpresaId.Name = "EmpresaId";
            EmpresaId.Visible = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 180, 216);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(117, 306);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(107, 37);
            btnGuardar.TabIndex = 23;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(148, 238);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(246, 27);
            txtNombre.TabIndex = 22;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(64, 241);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 21;
            lblNombre.Text = "Nombre:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(255, 306);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(107, 37);
            btnVolver.TabIndex = 19;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormModificarEmpresaObraSocial
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(502, 367);
            Controls.Add(dgvEmpresas);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnVolver);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarEmpresaObraSocial";
            StartPosition = FormStartPosition.CenterParent;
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
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn EmpresaId;
    }
}