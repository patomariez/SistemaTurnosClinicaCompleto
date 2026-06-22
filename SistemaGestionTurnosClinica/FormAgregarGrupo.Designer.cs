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
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewCheckBoxColumn();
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
            dgvAcciones.Columns.AddRange(new DataGridViewColumn[] { Column4, Column5, Column6, Column7, Column8 });
            dgvAcciones.Location = new Point(16, 173);
            dgvAcciones.Name = "dgvAcciones";
            dgvAcciones.RowHeadersWidth = 51;
            dgvAcciones.Size = new Size(831, 242);
            dgvAcciones.TabIndex = 52;
            dgvAcciones.CellValueChanged += dgvAcciones_CellValueChanged;
            dgvAcciones.CurrentCellDirtyStateChanged += dgvAcciones_CurrentCellDirtyStateChanged;
            // 
            // Column4
            // 
            Column4.HeaderText = "Nombre";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Descripción";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Módulo";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "Formulario";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.HeaderText = "Estado";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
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
            txtNombre.Location = new Point(122, 25);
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
            txtDescripcion.Location = new Point(423, 22);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(151, 27);
            txtDescripcion.TabIndex = 47;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(327, 25);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 46;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(47, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 45;
            lblNombre.Text = "Nombre:";
            // 
            // cmbFormulario
            // 
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(501, 124);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(175, 28);
            cmbFormulario.TabIndex = 57;
            // 
            // cmbModulo
            // 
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
            btnTodos.Location = new Point(731, 86);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(94, 29);
            btnTodos.TabIndex = 65;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(731, 40);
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
            lstAccionesGrupo.Location = new Point(911, 173);
            lstAccionesGrupo.Name = "lstAccionesGrupo";
            lstAccionesGrupo.Size = new Size(259, 244);
            lstAccionesGrupo.TabIndex = 66;
            // 
            // dgvGruposPadre
            // 
            dgvGruposPadre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGruposPadre.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGruposPadre.Location = new Point(16, 491);
            dgvGruposPadre.Name = "dgvGruposPadre";
            dgvGruposPadre.RowHeadersWidth = 51;
            dgvGruposPadre.Size = new Size(831, 188);
            dgvGruposPadre.TabIndex = 67;
            dgvGruposPadre.CellValueChanged += dgvGruposPadre_CellValueChanged;
            dgvGruposPadre.CurrentCellDirtyStateChanged += dgvGruposPadre_CurrentCellDirtyStateChanged;
            // 
            // lstGruposPadre
            // 
            lstGruposPadre.FormattingEnabled = true;
            lstGruposPadre.Location = new Point(911, 491);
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
            Name = "FormAgregarGrupo";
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
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewCheckBoxColumn Column8;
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
    }
}