namespace SistemaGestionTurnosClinica
{
    partial class FormModificarPlanObraSocial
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
            dgvPlanes = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            PlanId = new DataGridViewTextBoxColumn();
            cmbEmpresa = new ComboBox();
            lblEmpresa = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            lblDescuento = new Label();
            txtDescuento = new TextBox();
            btnTodos = new Button();
            btnFiltrar = new Button();
            btnVolver = new Button();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).BeginInit();
            SuspendLayout();
            // 
            // dgvPlanes
            // 
            dgvPlanes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlanes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlanes.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column1, Column4, PlanId });
            dgvPlanes.Location = new Point(12, 107);
            dgvPlanes.Name = "dgvPlanes";
            dgvPlanes.RowHeadersWidth = 51;
            dgvPlanes.Size = new Size(761, 234);
            dgvPlanes.TabIndex = 2;
            dgvPlanes.CellClick += dgvPlanes_CellClick;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Nombre";
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Descuento";
            Column3.HeaderText = "Descuento";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column1
            // 
            Column1.DataPropertyName = "NombreEmpresa";
            Column1.HeaderText = "Empresa";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Estado";
            Column4.HeaderText = "Estado";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // PlanId
            // 
            PlanId.DataPropertyName = "PlanId";
            PlanId.HeaderText = "PlanId";
            PlanId.MinimumWidth = 6;
            PlanId.Name = "PlanId";
            PlanId.Visible = false;
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(111, 21);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 6;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(20, 24);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 7;
            lblEmpresa.Text = "Empresa:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(287, 24);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 8;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(360, 21);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(181, 360);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(185, 39);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(530, 24);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(82, 20);
            lblDescuento.TabIndex = 13;
            lblDescuento.Text = "Descuento:";
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(634, 17);
            txtDescuento.MaxLength = 10;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(125, 27);
            txtDescuento.TabIndex = 14;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(779, 61);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(115, 37);
            btnTodos.TabIndex = 15;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(779, 12);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 16;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(407, 360);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 17;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(32, 73);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 18;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(111, 70);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 19;
            // 
            // FormModificarPlanObraSocial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(901, 411);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(btnVolver);
            Controls.Add(btnFiltrar);
            Controls.Add(btnTodos);
            Controls.Add(txtDescuento);
            Controls.Add(lblDescuento);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblEmpresa);
            Controls.Add(cmbEmpresa);
            Controls.Add(dgvPlanes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarPlanObraSocial";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar Plan de ObraSocial";
            Load += FormModificarPlanObraSocial_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvPlanes;
        private ComboBox cmbEmpresa;
        private Label lblEmpresa;
        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnGuardar;
        private Label lblDescuento;
        private TextBox txtDescuento;
        private Button btnTodos;
        private Button btnFiltrar;
        private Button btnVolver;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn PlanId;
    }
}