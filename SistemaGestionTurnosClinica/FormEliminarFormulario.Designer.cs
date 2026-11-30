namespace Vista
{
    partial class FormEliminarFormulario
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
            cmbModulo = new ComboBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblModulo = new Label();
            btnVolver = new Button();
            btnEliminar = new Button();
            btnFiltrar = new Button();
            btnTodos = new Button();
            dgvFormularios = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            lblPaginacion = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFormularios).BeginInit();
            SuspendLayout();
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(192, 61);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(151, 28);
            cmbModulo.TabIndex = 62;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(192, 19);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 61;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(106, 26);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 60;
            lblNombre.Text = "Nombre:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(109, 61);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 59;
            lblModulo.Text = "Módulo:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(346, 456);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 58;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(171, 456);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 34);
            btnEliminar.TabIndex = 57;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(398, 9);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 56;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(398, 52);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(115, 37);
            btnTodos.TabIndex = 55;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvFormularios
            // 
            dgvFormularios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFormularios.Columns.AddRange(new DataGridViewColumn[] { Column2, Column4 });
            dgvFormularios.Location = new Point(12, 104);
            dgvFormularios.Name = "dgvFormularios";
            dgvFormularios.RowHeadersWidth = 51;
            dgvFormularios.Size = new Size(610, 267);
            dgvFormularios.TabIndex = 54;
            dgvFormularios.CellClick += dgvFormularios_CellClick;
            dgvFormularios.CellFormatting += dgvFormularios_CellFormatting;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Módulo";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(39, 384);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(139, 29);
            btnAnterior.TabIndex = 83;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(463, 388);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(139, 29);
            btnSiguiente.TabIndex = 82;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // lblPaginacion
            // 
            lblPaginacion.AutoSize = true;
            lblPaginacion.Location = new Point(283, 388);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(87, 20);
            lblPaginacion.TabIndex = 84;
            lblPaginacion.Text = "Página 1 / 1";
            // 
            // FormEliminarFormulario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 502);
            Controls.Add(lblPaginacion);
            Controls.Add(btnAnterior);
            Controls.Add(btnSiguiente);
            Controls.Add(cmbModulo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblModulo);
            Controls.Add(btnVolver);
            Controls.Add(btnEliminar);
            Controls.Add(btnFiltrar);
            Controls.Add(btnTodos);
            Controls.Add(dgvFormularios);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarFormulario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Formulario";
            Load += FormEliminarFormulario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFormularios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbModulo;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblModulo;
        private Button btnVolver;
        private Button btnEliminar;
        private Button btnFiltrar;
        private Button btnTodos;
        private DataGridView dgvFormularios;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
        private Button btnAnterior;
        private Button btnSiguiente;
        private Label lblPaginacion;
    }
}