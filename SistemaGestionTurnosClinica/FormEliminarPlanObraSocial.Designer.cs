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
            PlanId = new DataGridViewTextBoxColumn();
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
            txtDescuento.Location = new Point(436, 33);
            txtDescuento.MaxLength = 10;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(113, 27);
            txtDescuento.TabIndex = 25;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(348, 36);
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
            txtNombre.Location = new Point(181, 86);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(232, 27);
            txtNombre.TabIndex = 22;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(108, 86);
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
            dgvPlanes.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column1, PlanId });
            dgvPlanes.Location = new Point(12, 137);
            dgvPlanes.Name = "dgvPlanes";
            dgvPlanes.RowHeadersWidth = 51;
            dgvPlanes.Size = new Size(761, 267);
            dgvPlanes.TabIndex = 18;
            dgvPlanes.CellClick += dgvPlanes_CellClick;
            dgvPlanes.CellFormatting += dgvPlanes_CellFormatting;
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
            // PlanId
            // 
            PlanId.DataPropertyName = "PlanId";
            PlanId.HeaderText = "PlanId";
            PlanId.MinimumWidth = 6;
            PlanId.Name = "PlanId";
            PlanId.Visible = false;
            // 
            // FormEliminarPlanObraSocial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(778, 469);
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
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn PlanId;
    }
}