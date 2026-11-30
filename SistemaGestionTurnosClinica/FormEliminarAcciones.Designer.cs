namespace Vista
{
    partial class FormEliminarAcciones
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
            cmbFormulario = new ComboBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblDescripcion = new Label();
            lblFormulario = new Label();
            lblModulo = new Label();
            btnVolver = new Button();
            btnEliminar = new Button();
            btnFiltrar = new Button();
            btnTodos = new Button();
            dgvAcciones = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            lblPaginacion = new Label();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).BeginInit();
            SuspendLayout();
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(590, 60);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(151, 28);
            cmbModulo.TabIndex = 53;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // cmbFormulario
            // 
            cmbFormulario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(590, 12);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(151, 28);
            cmbFormulario.TabIndex = 52;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(121, 56);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(344, 27);
            txtDescripcion.TabIndex = 51;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(121, 13);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 50;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(35, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 49;
            lblNombre.Text = "Nombre:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(12, 56);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 48;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(487, 12);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 47;
            lblFormulario.Text = "Formulario:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(507, 60);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 46;
            lblModulo.Text = "Módulo:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(497, 446);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 45;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(322, 446);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 34);
            btnEliminar.TabIndex = 44;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(809, 8);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 43;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(809, 51);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(115, 37);
            btnTodos.TabIndex = 42;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvAcciones
            // 
            dgvAcciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAcciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAcciones.Columns.AddRange(new DataGridViewColumn[] { Column2, Column1, Column3, Column4 });
            dgvAcciones.Location = new Point(12, 119);
            dgvAcciones.Name = "dgvAcciones";
            dgvAcciones.RowHeadersWidth = 51;
            dgvAcciones.Size = new Size(912, 267);
            dgvAcciones.TabIndex = 41;
            dgvAcciones.CellClick += dgvAcciones_CellClick;
            dgvAcciones.CellFormatting += dgvAcciones_CellFormatting;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column1
            // 
            Column1.HeaderText = "Descripción";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column3
            // 
            Column3.HeaderText = "Formulario";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Módulo";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // lblPaginacion
            // 
            lblPaginacion.AutoSize = true;
            lblPaginacion.Location = new Point(415, 396);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(87, 20);
            lblPaginacion.TabIndex = 82;
            lblPaginacion.Text = "Página 1 / 1";
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(102, 392);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(139, 29);
            btnAnterior.TabIndex = 81;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(708, 392);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(139, 29);
            btnSiguiente.TabIndex = 80;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // FormEliminarAcciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(943, 501);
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
            Controls.Add(btnEliminar);
            Controls.Add(btnFiltrar);
            Controls.Add(btnTodos);
            Controls.Add(dgvAcciones);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarAcciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Acciones";
            Load += FormEliminarAcciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbModulo;
        private ComboBox cmbFormulario;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblFormulario;
        private Label lblModulo;
        private Button btnVolver;
        private Button btnEliminar;
        private Button btnFiltrar;
        private Button btnTodos;
        private DataGridView dgvAcciones;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Label lblPaginacion;
        private Button btnAnterior;
        private Button btnSiguiente;
    }
}