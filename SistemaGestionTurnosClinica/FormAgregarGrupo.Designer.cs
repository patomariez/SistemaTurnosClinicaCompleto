namespace SistemaGestionTurnosClinica
{
    partial class FormAgregarGrupo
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
            lblAcciones = new Label();
            dgvAcciones = new DataGridView();
            Nombre = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Modulo = new DataGridViewTextBoxColumn();
            Formulario = new DataGridViewTextBoxColumn();
            Asignado = new DataGridViewCheckBoxColumn();
            AccionId = new DataGridViewTextBoxColumn();
            btnVolver = new Button();
            txtNombre = new TextBox();
            btnAgregar = new Button();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            lblNombre = new Label();
            cmbFormulario = new ComboBox();
            cmbModulo = new ComboBox();
            lblFormulario = new Label();
            lblModulo = new Label();
            btnTodos = new Button();
            btnFiltrar = new Button();
            lstAccionesGrupo = new ListBox();
            dgvGruposPadre = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewCheckBoxColumn();
            GrupoId = new DataGridViewTextBoxColumn();
            lstGruposPadre = new ListBox();
            lblDependeDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGruposPadre).BeginInit();
            SuspendLayout();
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Location = new Point(43, 95);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(71, 20);
            lblAcciones.TabIndex = 53;
            lblAcciones.Text = "Acciones:";
            // 
            // dgvAcciones
            // 
            dgvAcciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAcciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAcciones.Columns.AddRange(new DataGridViewColumn[] { Nombre, Descripcion, Modulo, Formulario, Asignado, AccionId });
            dgvAcciones.Location = new Point(16, 173);
            dgvAcciones.Name = "dgvAcciones";
            dgvAcciones.RowHeadersWidth = 51;
            dgvAcciones.Size = new Size(831, 242);
            dgvAcciones.TabIndex = 52;
            dgvAcciones.CellValueChanged += dgvAcciones_CellValueChanged;
            dgvAcciones.CurrentCellDirtyStateChanged += dgvAcciones_CurrentCellDirtyStateChanged;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            // 
            // Descripcion
            // 
            Descripcion.DataPropertyName = "Descripcion";
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            // 
            // Modulo
            // 
            Modulo.DataPropertyName = "Modulo";
            Modulo.HeaderText = "Módulo";
            Modulo.MinimumWidth = 6;
            Modulo.Name = "Modulo";
            // 
            // Formulario
            // 
            Formulario.DataPropertyName = "Formulario";
            Formulario.HeaderText = "Formulario";
            Formulario.MinimumWidth = 6;
            Formulario.Name = "Formulario";
            // 
            // Asignado
            // 
            Asignado.HeaderText = "Asignado";
            Asignado.MinimumWidth = 6;
            Asignado.Name = "Asignado";
            // 
            // AccionId
            // 
            AccionId.DataPropertyName = "AccionId";
            AccionId.HeaderText = "AccionId";
            AccionId.MinimumWidth = 6;
            AccionId.Name = "AccionId";
            AccionId.Visible = false;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(640, 707);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 51;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(200, 32);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 50;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(285, 707);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(185, 39);
            btnAgregar.TabIndex = 48;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(501, 29);
            txtDescripcion.MaxLength = 150;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(151, 27);
            txtDescripcion.TabIndex = 47;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(405, 32);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 46;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(125, 32);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 45;
            lblNombre.Text = "Nombre:";
            // 
            // cmbFormulario
            // 
            cmbFormulario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(501, 124);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(175, 28);
            cmbFormulario.TabIndex = 57;
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(200, 124);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(175, 28);
            cmbModulo.TabIndex = 56;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(402, 127);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 55;
            lblFormulario.Text = "Formulario:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(121, 127);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 54;
            lblModulo.Text = "Módulo:";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(704, 132);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(94, 29);
            btnTodos.TabIndex = 65;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(704, 86);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 64;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // lstAccionesGrupo
            // 
            lstAccionesGrupo.FormattingEnabled = true;
            lstAccionesGrupo.Location = new Point(902, 173);
            lstAccionesGrupo.Name = "lstAccionesGrupo";
            lstAccionesGrupo.Size = new Size(259, 244);
            lstAccionesGrupo.TabIndex = 66;
            // 
            // dgvGruposPadre
            // 
            dgvGruposPadre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGruposPadre.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGruposPadre.Columns.AddRange(new DataGridViewColumn[] { Column2, Column8, Column3, GrupoId });
            dgvGruposPadre.Location = new Point(16, 491);
            dgvGruposPadre.Name = "dgvGruposPadre";
            dgvGruposPadre.RowHeadersWidth = 51;
            dgvGruposPadre.Size = new Size(831, 188);
            dgvGruposPadre.TabIndex = 67;
            dgvGruposPadre.CellValueChanged += dgvGruposPadre_CellValueChanged;
            dgvGruposPadre.CurrentCellDirtyStateChanged += dgvGruposPadre_CurrentCellDirtyStateChanged;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Nombre";
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column8
            // 
            Column8.DataPropertyName = "Descripcion";
            Column8.HeaderText = "Descripción";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            // 
            // Column3
            // 
            Column3.HeaderText = "Asignado";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // GrupoId
            // 
            GrupoId.DataPropertyName = "GrupoId";
            GrupoId.HeaderText = "GrupoId";
            GrupoId.MinimumWidth = 6;
            GrupoId.Name = "GrupoId";
            GrupoId.Visible = false;
            // 
            // lstGruposPadre
            // 
            lstGruposPadre.FormattingEnabled = true;
            lstGruposPadre.Location = new Point(902, 491);
            lstGruposPadre.Name = "lstGruposPadre";
            lstGruposPadre.Size = new Size(259, 184);
            lstGruposPadre.TabIndex = 68;
            // 
            // lblDependeDe
            // 
            lblDependeDe.AutoSize = true;
            lblDependeDe.Location = new Point(43, 468);
            lblDependeDe.Name = "lblDependeDe";
            lblDependeDe.Size = new Size(94, 20);
            lblDependeDe.TabIndex = 69;
            lblDependeDe.Text = "Depende de:";
            // 
            // FormAgregarGrupo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1192, 758);
            Controls.Add(lblDependeDe);
            Controls.Add(lstGruposPadre);
            Controls.Add(dgvGruposPadre);
            Controls.Add(lstAccionesGrupo);
            Controls.Add(btnTodos);
            Controls.Add(btnFiltrar);
            Controls.Add(cmbFormulario);
            Controls.Add(cmbModulo);
            Controls.Add(lblFormulario);
            Controls.Add(lblModulo);
            Controls.Add(lblAcciones);
            Controls.Add(dgvAcciones);
            Controls.Add(btnVolver);
            Controls.Add(txtNombre);
            Controls.Add(btnAgregar);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNombre);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarGrupo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormAgregarGrupo";
            Load += FormAgregarGrupo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGruposPadre).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAcciones;
        private DataGridView dgvAcciones;
        private Button btnVolver;
        private TextBox txtNombre;
        private Button btnAgregar;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Label lblNombre;
        private ComboBox cmbFormulario;
        private ComboBox cmbModulo;
        private Label lblFormulario;
        private Label lblModulo;
        private Button btnTodos;
        private Button btnFiltrar;
        private ListBox lstAccionesGrupo;
        private DataGridView dgvGruposPadre;
        private ListBox lstGruposPadre;
        private Label lblDependeDe;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Modulo;
        private DataGridViewTextBoxColumn Formulario;
        private DataGridViewCheckBoxColumn Asignado;
        private DataGridViewTextBoxColumn AccionId;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewCheckBoxColumn Column3;
        private DataGridViewTextBoxColumn GrupoId;
    }
}