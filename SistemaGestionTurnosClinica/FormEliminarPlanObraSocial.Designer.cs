namespace SistemaGestionTurnosClinica
{
    partial class FormEliminarPlanObraSocial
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
            btnVolver = new Button();
            btnFiltrar = new Button();
            btnTodos = new Button();
            txtDescuento = new TextBox();
            lblDescuento = new Label();
            btnEliminar = new Button();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblEmpresa = new Label();
            cmbEmpresa = new ComboBox();
            dgvPlanes = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            PlanId = new DataGridViewTextBoxColumn();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(407, 423);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 28;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(639, 19);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 27;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(639, 81);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(115, 37);
            btnTodos.TabIndex = 26;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(386, 87);
            txtDescuento.MaxLength = 10;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(113, 27);
            txtDescuento.TabIndex = 25;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(282, 94);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(82, 20);
            lblDescuento.TabIndex = 24;
            lblDescuento.Text = "Descuento:";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(181, 423);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(185, 39);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(360, 36);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(232, 27);
            txtNombre.TabIndex = 22;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(287, 36);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 21;
            lblNombre.Text = "Nombre:";
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(20, 36);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 20;
            lblEmpresa.Text = "Empresa:";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(111, 33);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 19;
            // 
            // dgvPlanes
            // 
            dgvPlanes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlanes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlanes.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column1, Column4, PlanId });
            dgvPlanes.Location = new Point(12, 137);
            dgvPlanes.Name = "dgvPlanes";
            dgvPlanes.RowHeadersWidth = 51;
            dgvPlanes.Size = new Size(761, 267);
            dgvPlanes.TabIndex = 18;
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
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(111, 86);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 29;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(32, 86);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 30;
            lblEstado.Text = "Estado:";
            // 
            // FormEliminarPlanObraSocial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(778, 469);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(btnVolver);
            Controls.Add(btnFiltrar);
            Controls.Add(btnTodos);
            Controls.Add(txtDescuento);
            Controls.Add(lblDescuento);
            Controls.Add(btnEliminar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblEmpresa);
            Controls.Add(cmbEmpresa);
            Controls.Add(dgvPlanes);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarPlanObraSocial";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Plan de ObraSocial";
            Load += FormEliminarPlanObraSocial_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Button btnFiltrar;
        private Button btnTodos;
        private TextBox txtDescuento;
        private Label lblDescuento;
        private Button btnEliminar;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblEmpresa;
        private ComboBox cmbEmpresa;
        private DataGridView dgvPlanes;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn PlanId;
    }
}