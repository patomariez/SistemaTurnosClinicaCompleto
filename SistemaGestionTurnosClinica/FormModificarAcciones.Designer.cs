namespace Vista
{
    partial class FormModificarAcciones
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
            btnFiltrar = new Button();
            btnLimpiar = new Button();
            dgvAcciones = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            cmbModulo = new ComboBox();
            cmbFormulario = new ComboBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblDescripcion = new Label();
            lblFormulario = new Label();
            lblModulo = new Label();
            btnVolver = new Button();
            btnGuardar = new Button();
            lblPaginacion = new Label();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).BeginInit();
            SuspendLayout();
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(822, 13);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 30;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(822, 56);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(115, 37);
            btnLimpiar.TabIndex = 29;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnTodos_Click;
            // 
            // dgvAcciones
            // 
            dgvAcciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAcciones.Columns.AddRange(new DataGridViewColumn[] { Column2, Column1, Column3, Column4 });
            dgvAcciones.Location = new Point(25, 124);
            dgvAcciones.Name = "dgvAcciones";
            dgvAcciones.RowHeadersWidth = 51;
            dgvAcciones.Size = new Size(912, 267);
            dgvAcciones.TabIndex = 28;
            dgvAcciones.CellClick += dgvAcciones_CellClick;
            dgvAcciones.CellFormatting += dgvAcciones_CellFormatting;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Descripción";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Formulario";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Módulo";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(614, 18);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(151, 28);
            cmbModulo.TabIndex = 40;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // cmbFormulario
            // 
            cmbFormulario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(614, 65);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(151, 28);
            cmbFormulario.TabIndex = 39;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(134, 61);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(344, 27);
            txtDescripcion.TabIndex = 38;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(134, 18);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 37;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(48, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 36;
            lblNombre.Text = "Nombre:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(25, 61);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 35;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(511, 65);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 34;
            lblFormulario.Text = "Formulario:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(531, 18);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 33;
            lblModulo.Text = "Módulo:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(497, 469);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 32;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(329, 469);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(116, 34);
            btnGuardar.TabIndex = 31;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblPaginacion
            // 
            lblPaginacion.AutoSize = true;
            lblPaginacion.Location = new Point(417, 409);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(87, 20);
            lblPaginacion.TabIndex = 79;
            lblPaginacion.Text = "Página 1 / 1";
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(104, 405);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(139, 29);
            btnAnterior.TabIndex = 78;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(710, 405);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(139, 29);
            btnSiguiente.TabIndex = 77;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // FormModificarAcciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(964, 515);
            Controls.Add(lblPaginacion);
            Controls.Add(btnAnterior);
            Controls.Add(btnSiguiente);
            Controls.Add(cmbModulo);
            Controls.Add(cmbFormulario);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(lblFormulario);
            Controls.Add(lblModulo);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(btnFiltrar);
            Controls.Add(btnLimpiar);
            Controls.Add(dgvAcciones);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarAcciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar Acciones";
            Load += FormModificarAcciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFiltrar;
        private Button btnLimpiar;
        private DataGridView dgvAcciones;
        private ComboBox cmbModulo;
        private ComboBox cmbFormulario;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblFormulario;
        private Label lblModulo;
        private Button btnVolver;
        private Button btnGuardar;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Label lblPaginacion;
        private Button btnAnterior;
        private Button btnSiguiente;
    }
}