namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarAccionesUsuario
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
            clbAcciones = new CheckedListBox();
            cmbFormulario = new ComboBox();
            cmbModulo = new ComboBox();
            lblFormulario = new Label();
            lblModulo = new Label();
            btnGuardar = new Button();
            btnVolver = new Button();
            dgvUsuarios = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnTodos = new Button();
            btnFiltrar = new Button();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtUsuario = new TextBox();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            lblUsuario = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblAcciones = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // clbAcciones
            // 
            clbAcciones.FormattingEnabled = true;
            clbAcciones.Items.AddRange(new object[] { "Acción 1", "Acción 2", "Acción 3" });
            clbAcciones.Location = new Point(928, 238);
            clbAcciones.Name = "clbAcciones";
            clbAcciones.Size = new Size(150, 114);
            clbAcciones.TabIndex = 9;
            // 
            // cmbFormulario
            // 
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(928, 154);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(175, 28);
            cmbFormulario.TabIndex = 8;
            cmbFormulario.SelectedIndexChanged += cmbFormulario_SelectedIndexChanged;
            // 
            // cmbModulo
            // 
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(928, 99);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(175, 28);
            cmbModulo.TabIndex = 7;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(829, 157);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 6;
            lblFormulario.Text = "Formulario:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(849, 102);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 5;
            lblModulo.Text = "Módulo:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(823, 382);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 46);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(978, 382);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(135, 46);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvUsuarios.Location = new Point(12, 105);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(774, 336);
            dgvUsuarios.TabIndex = 10;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Usuario";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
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
            Column3.HeaderText = "Apellido";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Estado";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Grupos";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(692, 57);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(94, 29);
            btnTodos.TabIndex = 32;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(692, 15);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 31;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(115, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(199, 27);
            txtNombre.TabIndex = 30;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(115, 62);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(199, 27);
            txtApellido.TabIndex = 29;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(431, 12);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(199, 27);
            txtUsuario.TabIndex = 28;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(353, 57);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 27;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(431, 57);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(138, 28);
            cmbEstado.TabIndex = 26;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(348, 15);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 25;
            lblUsuario.Text = "Usuario:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(27, 65);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 24;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(27, 12);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 23;
            lblNombre.Text = "Nombre:";
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Location = new Point(842, 221);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(71, 20);
            lblAcciones.TabIndex = 33;
            lblAcciones.Text = "Acciones:";
            // 
            // FormGestionarAccionesUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1143, 450);
            Controls.Add(lblAcciones);
            Controls.Add(btnTodos);
            Controls.Add(btnFiltrar);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(txtUsuario);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(lblUsuario);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(btnGuardar);
            Controls.Add(btnVolver);
            Controls.Add(dgvUsuarios);
            Controls.Add(clbAcciones);
            Controls.Add(cmbFormulario);
            Controls.Add(cmbModulo);
            Controls.Add(lblFormulario);
            Controls.Add(lblModulo);
            Name = "FormGestionarAccionesUsuario";
            Text = "Gestionar Acciones de Usuario";
            Load += FormGestionarAccionesUsuario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox clbAcciones;
        private ComboBox cmbFormulario;
        private ComboBox cmbModulo;
        private Label lblFormulario;
        private Label lblModulo;
        private Button btnGuardar;
        private Button btnVolver;
        private DataGridView dgvUsuarios;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Button btnTodos;
        private Button btnFiltrar;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtUsuario;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Label lblUsuario;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblAcciones;
    }
}