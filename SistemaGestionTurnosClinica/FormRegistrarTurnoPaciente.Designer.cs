namespace SistemaGestionTurnosClinica
{
    partial class FormRegistrarTurnoPaciente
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
            btnConfirmarTurno = new Button();
            dgvHoras = new DataGridView();
            Column7 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            lblFecha = new Label();
            lblMedico = new Label();
            lblEspecialidad = new Label();
            dtpFecha = new DateTimePicker();
            cmbMedico = new ComboBox();
            cmbEspecialidad = new ComboBox();
            dgvPacientes = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            btnTodos = new Button();
            btnFiltrar = new Button();
            txtTelefono = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtMail = new TextBox();
            txtUsuario = new TextBox();
            lblNombre = new Label();
            lblApellido = new Label();
            lblTelefono = new Label();
            lblMail = new Label();
            lblUsuario = new Label();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(341, 602);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(138, 39);
            btnVolver.TabIndex = 17;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Location = new Point(149, 602);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(138, 39);
            btnConfirmarTurno.TabIndex = 16;
            btnConfirmarTurno.Text = "Confirmar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // dgvHoras
            // 
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { Column7, Column1 });
            dgvHoras.Location = new Point(604, 382);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.Size = new Size(326, 186);
            dgvHoras.TabIndex = 15;
            dgvHoras.CellClick += dgvHoras_CellClick;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "MedicoNombre";
            Column7.HeaderText = "Médico";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Hora";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(166, 481);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 14;
            lblFecha.Text = "Fecha:";
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(154, 431);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 13;
            lblMedico.Text = "Médico:";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(120, 382);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 12;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(248, 476);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(288, 27);
            dtpFecha.TabIndex = 11;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(248, 428);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(151, 28);
            cmbMedico.TabIndex = 10;
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(248, 382);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(151, 28);
            cmbEspecialidad.TabIndex = 9;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // dgvPacientes
            // 
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4, Column5, Column6 });
            dgvPacientes.Location = new Point(21, 162);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.Size = new Size(823, 188);
            dgvPacientes.TabIndex = 18;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            // 
            // Column2
            // 
            Column2.HeaderText = "Usuario";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Nombre";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Apellido";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Teléfono";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Email";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(719, 84);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(125, 47);
            btnTodos.TabIndex = 123;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(719, 14);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(126, 45);
            btnFiltrar.TabIndex = 122;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(341, 64);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 121;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(112, 61);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 120;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(112, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 119;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(341, 23);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 118;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(580, 68);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 117;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(13, 23);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 116;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(11, 64);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 115;
            lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(260, 68);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 114;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(294, 23);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 113;
            lblMail.Text = "Mail:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(512, 71);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 112;
            lblUsuario.Text = "Usuario:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(279, 539);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 124;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // FormRegistrarTurnoPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(942, 674);
            Controls.Add(btnBuscar);
            Controls.Add(btnTodos);
            Controls.Add(btnFiltrar);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtMail);
            Controls.Add(txtUsuario);
            Controls.Add(lblNombre);
            Controls.Add(lblApellido);
            Controls.Add(lblTelefono);
            Controls.Add(lblMail);
            Controls.Add(lblUsuario);
            Controls.Add(dgvPacientes);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(dgvHoras);
            Controls.Add(lblFecha);
            Controls.Add(lblMedico);
            Controls.Add(lblEspecialidad);
            Controls.Add(dtpFecha);
            Controls.Add(cmbMedico);
            Controls.Add(cmbEspecialidad);
            Name = "FormRegistrarTurnoPaciente";
            Text = "Registrar Turno de Paciente";
            Load += FormRegistrarTurnoPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private Button btnConfirmarTurno;
        private DataGridView dgvHoras;
        private Label lblFecha;
        private Label lblMedico;
        private Label lblEspecialidad;
        private DateTimePicker dtpFecha;
        private ComboBox cmbMedico;
        private ComboBox cmbEspecialidad;
        private DataGridView dgvPacientes;
        private Button btnTodos;
        private Button btnFiltrar;
        private TextBox txtTelefono;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtMail;
        private TextBox txtUsuario;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblTelefono;
        private Label lblMail;
        private Label lblUsuario;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column1;
        private Button btnBuscar;
    }
}