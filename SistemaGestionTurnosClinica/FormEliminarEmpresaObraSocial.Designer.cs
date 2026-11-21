namespace SistemaGestionTurnosClinica
{
    partial class FormEliminarEmpresaObraSocial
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
            EmpresaId = new DataGridViewTextBoxColumn();
            btnEliminar = new Button();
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
            dgvEmpresas.Columns.AddRange(new DataGridViewColumn[] { Column4, Column1, EmpresaId });
            dgvEmpresas.Location = new Point(23, 22);
            dgvEmpresas.Name = "dgvEmpresas";
            dgvEmpresas.RowHeadersWidth = 51;
            dgvEmpresas.Size = new Size(433, 188);
            dgvEmpresas.TabIndex = 38;
            dgvEmpresas.CellClick += dgvEmpresas_CellClick;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Nombre";
            Column4.HeaderText = "Nombre";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Estado";
            Column1.HeaderText = "Estado";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // EmpresaId
            // 
            EmpresaId.DataPropertyName = "EmpresaId";
            EmpresaId.HeaderText = "EmpresaId";
            EmpresaId.MinimumWidth = 6;
            EmpresaId.Name = "EmpresaId";
            EmpresaId.Visible = false;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(133, 280);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 37);
            btnEliminar.TabIndex = 37;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(102, 229);
            txtNombre.Name = "txtNombre";
            txtNombre.ReadOnly = true;
            txtNombre.Size = new Size(219, 27);
            txtNombre.TabIndex = 36;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(27, 232);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 35;
            lblNombre.Text = "Nombre:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(255, 282);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(89, 35);
            btnVolver.TabIndex = 34;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormEliminarEmpresaObraSocial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(472, 342);
            Controls.Add(dgvEmpresas);
            Controls.Add(btnEliminar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnVolver);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarEmpresaObraSocial";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Empresa de ObraSocial";
            Load += FormEliminarEmpresaObraSocial_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmpresas;
        private Button btnEliminar;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnVolver;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn EmpresaId;
    }
}