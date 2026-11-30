namespace SistemaGestionTurnosClinica
{
    partial class FormModificarGrupos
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
            txtNombre = new TextBox();
            lblEstado = new Label();
            btnGuardar = new Button();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            lblNombre = new Label();
            dgvGrupos = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            cmbEstado = new ComboBox();
            dgvAcciones = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewCheckBoxColumn();
            lblAcciones = new Label();
            lblGrupos = new Label();
            cmbFormulario = new ComboBox();
            cmbModulo = new ComboBox();
            lblFormulario = new Label();
            lblModulo = new Label();
            btnTodos = new Button();
            lstAccionesGrupo = new ListBox();
            lblDependeDe = new Label();
            lstGruposPadre = new ListBox();
            dgvGruposPadre = new DataGridView();
            lblPaginacion = new Label();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGrupos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGruposPadre).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(965, 273);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 39;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(999, 63);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 36;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(936, 162);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 35;
            lblEstado.Text = "Estado:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(965, 228);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(185, 39);
            btnGuardar.TabIndex = 34;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(999, 108);
            txtDescripcion.MaxLength = 150;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(151, 27);
            txtDescripcion.TabIndex = 33;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(903, 111);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 32;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(924, 63);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 31;
            lblNombre.Text = "Nombre:";
            // 
            // dgvGrupos
            // 
            dgvGrupos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrupos.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column1 });
            dgvGrupos.Location = new Point(12, 36);
            dgvGrupos.Name = "dgvGrupos";
            dgvGrupos.RowHeadersWidth = 51;
            dgvGrupos.Size = new Size(803, 242);
            dgvGrupos.TabIndex = 29;
            dgvGrupos.CellClick += dgvGrupos_CellClick;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Descripción";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Estado";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(999, 159);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(117, 28);
            cmbEstado.TabIndex = 30;
            // 
            // dgvAcciones
            // 
            dgvAcciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAcciones.Columns.AddRange(new DataGridViewColumn[] { Column4, Column5, Column6, Column7, Column8 });
            dgvAcciones.Location = new Point(12, 347);
            dgvAcciones.Name = "dgvAcciones";
            dgvAcciones.RowHeadersWidth = 51;
            dgvAcciones.Size = new Size(803, 268);
            dgvAcciones.TabIndex = 40;
            dgvAcciones.CellFormatting += dgvAcciones_CellFormatting;
            dgvAcciones.CellValueChanged += dgvAcciones_CellValueChanged;
            dgvAcciones.CurrentCellDirtyStateChanged += dgvAcciones_CurrentCellDirtyStateChanged;
            // 
            // Column4
            // 
            Column4.HeaderText = "Nombre";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Descripción";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Módulo";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "Formulario";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // Column8
            // 
            Column8.HeaderText = "Estado";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.Width = 125;
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Location = new Point(29, 316);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(71, 20);
            lblAcciones.TabIndex = 41;
            lblAcciones.Text = "Acciones:";
            // 
            // lblGrupos
            // 
            lblGrupos.AutoSize = true;
            lblGrupos.Location = new Point(20, 9);
            lblGrupos.Name = "lblGrupos";
            lblGrupos.Size = new Size(59, 20);
            lblGrupos.TabIndex = 42;
            lblGrupos.Text = "Grupos:";
            // 
            // cmbFormulario
            // 
            cmbFormulario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(504, 313);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(175, 28);
            cmbFormulario.TabIndex = 61;
            cmbFormulario.SelectedIndexChanged += cmbFormulario_SelectedIndexChanged;
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(203, 313);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(175, 28);
            cmbModulo.TabIndex = 60;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(405, 316);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 59;
            lblFormulario.Text = "Formulario:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(124, 316);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 58;
            lblModulo.Text = "Módulo:";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(721, 316);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(94, 29);
            btnTodos.TabIndex = 63;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // lstAccionesGrupo
            // 
            lstAccionesGrupo.FormattingEnabled = true;
            lstAccionesGrupo.Location = new Point(866, 347);
            lstAccionesGrupo.Name = "lstAccionesGrupo";
            lstAccionesGrupo.Size = new Size(339, 264);
            lstAccionesGrupo.TabIndex = 65;
            // 
            // lblDependeDe
            // 
            lblDependeDe.AutoSize = true;
            lblDependeDe.Location = new Point(29, 665);
            lblDependeDe.Name = "lblDependeDe";
            lblDependeDe.Size = new Size(94, 20);
            lblDependeDe.TabIndex = 72;
            lblDependeDe.Text = "Depende de:";
            // 
            // lstGruposPadre
            // 
            lstGruposPadre.FormattingEnabled = true;
            lstGruposPadre.Location = new Point(871, 688);
            lstGruposPadre.Name = "lstGruposPadre";
            lstGruposPadre.Size = new Size(339, 184);
            lstGruposPadre.TabIndex = 71;
            // 
            // dgvGruposPadre
            // 
            dgvGruposPadre.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGruposPadre.Location = new Point(12, 688);
            dgvGruposPadre.Name = "dgvGruposPadre";
            dgvGruposPadre.RowHeadersWidth = 51;
            dgvGruposPadre.Size = new Size(803, 188);
            dgvGruposPadre.TabIndex = 70;
            dgvGruposPadre.CellValueChanged += dgvGruposPadre_CellValueChanged;
            dgvGruposPadre.CurrentCellDirtyStateChanged += dgvGruposPadre_CurrentCellDirtyStateChanged;
            // 
            // lblPaginacion
            // 
            lblPaginacion.AutoSize = true;
            lblPaginacion.Location = new Point(356, 625);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(87, 20);
            lblPaginacion.TabIndex = 82;
            lblPaginacion.Text = "Página 1 / 1";
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(43, 621);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(139, 29);
            btnAnterior.TabIndex = 81;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(649, 621);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(139, 29);
            btnSiguiente.TabIndex = 80;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // FormModificarGrupos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1222, 901);
            Controls.Add(lblPaginacion);
            Controls.Add(btnAnterior);
            Controls.Add(btnSiguiente);
            Controls.Add(lblDependeDe);
            Controls.Add(lstGruposPadre);
            Controls.Add(dgvGruposPadre);
            Controls.Add(lstAccionesGrupo);
            Controls.Add(btnTodos);
            Controls.Add(cmbFormulario);
            Controls.Add(cmbModulo);
            Controls.Add(lblFormulario);
            Controls.Add(lblModulo);
            Controls.Add(lblGrupos);
            Controls.Add(lblAcciones);
            Controls.Add(dgvAcciones);
            Controls.Add(btnVolver);
            Controls.Add(txtNombre);
            Controls.Add(lblEstado);
            Controls.Add(btnGuardar);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNombre);
            Controls.Add(cmbEstado);
            Controls.Add(dgvGrupos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarGrupos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar Grupos";
            Load += FormModificarGrupos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGrupos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAcciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGruposPadre).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private TextBox txtNombre;
        private Label lblEstado;
        private Button btnGuardar;
        private TextBox txtDescripcion;
        private Label lblDescripcion;
        private Label lblNombre;
        private DataGridView dgvGrupos;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column1;
        private ComboBox cmbEstado;
        private DataGridView dgvAcciones;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewCheckBoxColumn Column8;
        private Label lblAcciones;
        private Label lblGrupos;
        private ComboBox cmbFormulario;
        private ComboBox cmbModulo;
        private Label lblFormulario;
        private Label lblModulo;
        private Button btnTodos;
        private ListBox lstAccionesGrupo;
        private Label lblDependeDe;
        private ListBox lstGruposPadre;
        private DataGridView dgvGruposPadre;
        private Label lblPaginacion;
        private Button btnAnterior;
        private Button btnSiguiente;
    }
}