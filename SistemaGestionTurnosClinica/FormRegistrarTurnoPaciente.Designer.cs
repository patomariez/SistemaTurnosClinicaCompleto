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
            Column8 = new DataGridViewTextBoxColumn();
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
            btnBuscarHorarios = new Button();
            panel1 = new Panel();
            btnAltaRapidaPaciente = new Button();
            lblUsuarioPaciente = new Label();
            lblPacienteSeleccionado = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVolver.Location = new Point(588, 674);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(87, 27);
            btnVolver.TabIndex = 17;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnConfirmarTurno.Location = new Point(309, 666);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(156, 43);
            btnConfirmarTurno.TabIndex = 16;
            btnConfirmarTurno.Text = "Reservar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // dgvHoras
            // 
            dgvHoras.AllowUserToAddRows = false;
            dgvHoras.AllowUserToDeleteRows = false;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { Column7, Column1, Column8 });
            dgvHoras.Dock = DockStyle.Fill;
            dgvHoras.Location = new Point(464, 3);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.ReadOnly = true;
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoras.Size = new Size(543, 254);
            dgvHoras.TabIndex = 15;
            dgvHoras.CellClick += dgvHoras_CellClick;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "MedicoNombre";
            Column7.HeaderText = "Médico";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Hora";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column8
            // 
            Column8.HeaderText = "Especialidad";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            Column8.Width = 125;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(116, 123);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 14;
            lblFecha.Text = "Fecha:";
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(104, 73);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 13;
            lblMedico.Text = "Médico:";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(69, 27);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 12;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(171, 118);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(125, 27);
            dtpFecha.TabIndex = 11;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(171, 70);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(178, 28);
            cmbMedico.TabIndex = 10;
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(171, 24);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(178, 28);
            cmbEspecialidad.TabIndex = 9;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4, Column5, Column6 });
            dgvPacientes.Location = new Point(12, 144);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.Size = new Size(988, 188);
            dgvPacientes.TabIndex = 18;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            dgvPacientes.CellFormatting += dgvPacientes_CellFormatting;
            // 
            // Column2
            // 
            Column2.HeaderText = "Usuario";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Nombre";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Apellido";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Teléfono";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Email";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 125;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(825, 85);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(125, 47);
            btnTodos.TabIndex = 123;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(825, 15);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(126, 45);
            btnFiltrar.TabIndex = 122;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(397, 63);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 121;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(149, 62);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 120;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(149, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 119;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(144, 105);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 118;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(397, 21);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 117;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(76, 27);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 116;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(74, 68);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 115;
            lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(316, 66);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 114;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(97, 105);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 113;
            lblMail.Text = "Mail:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(329, 24);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 112;
            lblUsuario.Text = "Usuario:";
            // 
            // btnBuscarHorarios
            // 
            btnBuscarHorarios.Location = new Point(151, 186);
            btnBuscarHorarios.Name = "btnBuscarHorarios";
            btnBuscarHorarios.Size = new Size(143, 29);
            btnBuscarHorarios.TabIndex = 124;
            btnBuscarHorarios.Text = "Buscar Horarios";
            btnBuscarHorarios.UseVisualStyleBackColor = true;
            btnBuscarHorarios.Click += btnBuscar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(btnAltaRapidaPaciente);
            panel1.Controls.Add(lblUsuarioPaciente);
            panel1.Controls.Add(lblPacienteSeleccionado);
            panel1.Controls.Add(txtTelefono);
            panel1.Controls.Add(txtMail);
            panel1.Controls.Add(dgvPacientes);
            panel1.Controls.Add(btnTodos);
            panel1.Controls.Add(lblUsuario);
            panel1.Controls.Add(btnFiltrar);
            panel1.Controls.Add(lblMail);
            panel1.Controls.Add(lblTelefono);
            panel1.Controls.Add(lblApellido);
            panel1.Controls.Add(txtApellido);
            panel1.Controls.Add(lblNombre);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(txtUsuario);
            panel1.Location = new Point(5, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 357);
            panel1.TabIndex = 125;
            // 
            // btnAltaRapidaPaciente
            // 
            btnAltaRapidaPaciente.Location = new Point(618, 36);
            btnAltaRapidaPaciente.Name = "btnAltaRapidaPaciente";
            btnAltaRapidaPaciente.Size = new Size(138, 65);
            btnAltaRapidaPaciente.TabIndex = 127;
            btnAltaRapidaPaciente.Text = "Nuevo Paciente";
            btnAltaRapidaPaciente.UseVisualStyleBackColor = true;
            btnAltaRapidaPaciente.Click += btnAltaRapidaPaciente_Click;
            // 
            // lblUsuarioPaciente
            // 
            lblUsuarioPaciente.AutoSize = true;
            lblUsuarioPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuarioPaciente.Location = new Point(406, 335);
            lblUsuarioPaciente.Name = "lblUsuarioPaciente";
            lblUsuarioPaciente.Size = new Size(0, 20);
            lblUsuarioPaciente.TabIndex = 127;
            // 
            // lblPacienteSeleccionado
            // 
            lblPacienteSeleccionado.AutoSize = true;
            lblPacienteSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPacienteSeleccionado.Location = new Point(251, 335);
            lblPacienteSeleccionado.Name = "lblPacienteSeleccionado";
            lblPacienteSeleccionado.Size = new Size(166, 20);
            lblPacienteSeleccionado.TabIndex = 126;
            lblPacienteSeleccionado.Text = "Paciente Seleccionado:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.6435661F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54.3564339F));
            tableLayoutPanel1.Controls.Add(dgvHoras, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Location = new Point(2, 389);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1010, 260);
            tableLayoutPanel1.TabIndex = 126;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnBuscarHorarios);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(lblFecha);
            panel2.Controls.Add(cmbEspecialidad);
            panel2.Controls.Add(lblMedico);
            panel2.Controls.Add(cmbMedico);
            panel2.Controls.Add(lblEspecialidad);
            panel2.Controls.Add(dtpFecha);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(455, 254);
            panel2.TabIndex = 126;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(406, 335);
            label1.Name = "label1";
            label1.Size = new Size(244, 20);
            label1.TabIndex = 127;
            label1.Text = "(usuario del paciente seleccionado)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 335);
            label2.Name = "label2";
            label2.Size = new Size(160, 20);
            label2.TabIndex = 126;
            label2.Text = "Paciente Seleccionado:";
            // 
            // button1
            // 
            button1.Location = new Point(676, 85);
            button1.Name = "button1";
            button1.Size = new Size(125, 47);
            button1.TabIndex = 123;
            button1.Text = "Todos";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(676, 15);
            button2.Name = "button2";
            button2.Size = new Size(126, 45);
            button2.TabIndex = 122;
            button2.Text = "Filtrar";
            button2.UseVisualStyleBackColor = true;
            // 
            // FormRegistrarTurnoPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1020, 718);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarTurno);
            MaximizeBox = false;
            Name = "FormRegistrarTurnoPaciente";
            Text = "Registrar Turno de Paciente";
            Load += FormRegistrarTurnoPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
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
        private Button btnBuscarHorarios;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblUsuarioPaciente;
        private Label lblPacienteSeleccionado;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column8;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Button button1;
        private Button button2;
        private Button btnAltaRapidaPaciente;
    }
}