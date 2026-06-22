namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarGruposUsuario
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
            btnGuardar = new Button();
            btnVolver = new Button();
            dgvUsuarios = new DataGridView();
            Usuario = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Apellido = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            UsuarioId = new DataGridViewTextBoxColumn();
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
            clbGrupos = new CheckedListBox();
            lblGrupos = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(849, 255);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 46);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(1016, 255);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(135, 46);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { Usuario, Nombre, Apellido, Estado, UsuarioId });
            dgvUsuarios.Location = new Point(12, 106);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(783, 259);
            dgvUsuarios.TabIndex = 10;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            // 
            // Usuario
            // 
            Usuario.DataPropertyName = "Usuario";
            Usuario.HeaderText = "Usuario";
            Usuario.MinimumWidth = 6;
            Usuario.Name = "Usuario";
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            // 
            // Apellido
            // 
            Apellido.DataPropertyName = "Apellido";
            Apellido.HeaderText = "Apellido";
            Apellido.MinimumWidth = 6;
            Apellido.Name = "Apellido";
            // 
            // Estado
            // 
            Estado.DataPropertyName = "Estado";
            Estado.HeaderText = "Estado";
            Estado.MinimumWidth = 6;
            Estado.Name = "Estado";
            // 
            // UsuarioId
            // 
            UsuarioId.DataPropertyName = "UsuarioId";
            UsuarioId.HeaderText = "UsuarioId";
            UsuarioId.MinimumWidth = 6;
            UsuarioId.Name = "UsuarioId";
            UsuarioId.Visible = false;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(686, 57);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(94, 29);
            btnTodos.TabIndex = 22;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(686, 15);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 21;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(109, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(199, 27);
            txtNombre.TabIndex = 20;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(109, 62);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(199, 27);
            txtApellido.TabIndex = 19;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(425, 12);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(199, 27);
            txtUsuario.TabIndex = 18;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(347, 57);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 17;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(425, 57);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(138, 28);
            cmbEstado.TabIndex = 16;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(342, 15);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 15;
            lblUsuario.Text = "Usuario:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(21, 65);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 14;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(21, 12);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 13;
            lblNombre.Text = "Nombre:";
            // 
            // clbGrupos
            // 
            clbGrupos.FormattingEnabled = true;
            clbGrupos.Items.AddRange(new object[] { "Paciente", "Médico", "Recepcionista", "Administrador" });
            clbGrupos.Location = new Point(872, 72);
            clbGrupos.Name = "clbGrupos";
            clbGrupos.Size = new Size(256, 158);
            clbGrupos.TabIndex = 23;
            // 
            // lblGrupos
            // 
            lblGrupos.AutoSize = true;
            lblGrupos.Location = new Point(872, 36);
            lblGrupos.Name = "lblGrupos";
            lblGrupos.Size = new Size(59, 20);
            lblGrupos.TabIndex = 24;
            lblGrupos.Text = "Grupos:";
            // 
            // FormGestionarGruposUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1229, 388);
            Controls.Add(lblGrupos);
            Controls.Add(clbGrupos);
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
            Name = "FormGestionarGruposUsuario";
            Text = "Gestionar Grupos de Usuario";
            Load += FormGestionarGruposUsuario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnVolver;
        private DataGridView dgvUsuarios;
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
        private CheckedListBox clbGrupos;
        private Label lblGrupos;
        private DataGridViewTextBoxColumn Usuario;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Apellido;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn UsuarioId;
    }
}