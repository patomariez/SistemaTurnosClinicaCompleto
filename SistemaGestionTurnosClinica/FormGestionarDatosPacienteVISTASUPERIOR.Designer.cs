namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarDatosPacienteVISTASUPERIOR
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
            cmbEstado = new ComboBox();
            lblEstado = new Label();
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
            lblUsuarioPaciente = new Label();
            lblPacienteSeleccionado = new Label();
            dgvPacientes = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            lblOpcional = new Label();
            lblHistorial = new Label();
            txtHistorial = new TextBox();
            grbObraSocial = new GroupBox();
            cmbPlan = new ComboBox();
            lblPlan = new Label();
            cmbEmpresa = new ComboBox();
            lblEmpresa = new Label();
            cmbTipoSanguineo = new ComboBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtDni = new TextBox();
            txtDireccion = new TextBox();
            lblDni = new Label();
            lblFechaNacimiento = new Label();
            lblDireccion = new Label();
            lblTipoSanguineo = new Label();
            btnGuardar = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            grbObraSocial.SuspendLayout();
            SuspendLayout();
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(146, 112);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 88;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(64, 115);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 87;
            lblEstado.Text = "Estado:";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(753, 93);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(125, 47);
            btnTodos.TabIndex = 86;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(753, 23);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(126, 45);
            btnFiltrar.TabIndex = 85;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(375, 73);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 84;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(146, 70);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 83;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(146, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 82;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(375, 32);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 81;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(614, 77);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 80;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(47, 32);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 79;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(45, 73);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 78;
            lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(294, 77);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 77;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(328, 32);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 76;
            lblMail.Text = "Mail:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(546, 80);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 75;
            lblUsuario.Text = "Usuario:";
            // 
            // lblUsuarioPaciente
            // 
            lblUsuarioPaciente.AutoSize = true;
            lblUsuarioPaciente.Location = new Point(354, 385);
            lblUsuarioPaciente.Name = "lblUsuarioPaciente";
            lblUsuarioPaciente.Size = new Size(244, 20);
            lblUsuarioPaciente.TabIndex = 74;
            lblUsuarioPaciente.Text = "(usuario del paciente seleccionado)";
            // 
            // lblPacienteSeleccionado
            // 
            lblPacienteSeleccionado.AutoSize = true;
            lblPacienteSeleccionado.Location = new Point(184, 385);
            lblPacienteSeleccionado.Name = "lblPacienteSeleccionado";
            lblPacienteSeleccionado.Size = new Size(160, 20);
            lblPacienteSeleccionado.TabIndex = 73;
            lblPacienteSeleccionado.Text = "Paciente Seleccionado:";
            // 
            // dgvPacientes
            // 
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dgvPacientes.Location = new Point(12, 172);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.Size = new Size(925, 188);
            dgvPacientes.TabIndex = 72;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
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
            Column4.HeaderText = "Telefono";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Email";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Estado";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // lblOpcional
            // 
            lblOpcional.AutoSize = true;
            lblOpcional.Location = new Point(345, 699);
            lblOpcional.Name = "lblOpcional";
            lblOpcional.Size = new Size(79, 20);
            lblOpcional.TabIndex = 71;
            lblOpcional.Text = "(Opcional)";
            // 
            // lblHistorial
            // 
            lblHistorial.AutoSize = true;
            lblHistorial.Location = new Point(100, 669);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(122, 20);
            lblHistorial.TabIndex = 70;
            lblHistorial.Text = "Historial Médico:";
            // 
            // txtHistorial
            // 
            txtHistorial.Location = new Point(251, 669);
            txtHistorial.Name = "txtHistorial";
            txtHistorial.Size = new Size(268, 27);
            txtHistorial.TabIndex = 69;
            // 
            // grbObraSocial
            // 
            grbObraSocial.Controls.Add(cmbPlan);
            grbObraSocial.Controls.Add(lblPlan);
            grbObraSocial.Controls.Add(cmbEmpresa);
            grbObraSocial.Controls.Add(lblEmpresa);
            grbObraSocial.Location = new Point(544, 439);
            grbObraSocial.Name = "grbObraSocial";
            grbObraSocial.Size = new Size(286, 257);
            grbObraSocial.TabIndex = 68;
            grbObraSocial.TabStop = false;
            grbObraSocial.Text = "Obra Social";
            // 
            // cmbPlan
            // 
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(123, 116);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(151, 28);
            cmbPlan.TabIndex = 16;
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(28, 119);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(40, 20);
            lblPlan.TabIndex = 15;
            lblPlan.Text = "Plan:";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(123, 68);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 11;
            cmbEmpresa.SelectedIndexChanged += cmbEmpresa_SelectedIndexChanged;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(28, 71);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 14;
            lblEmpresa.Text = "Empresa:";
            // 
            // cmbTipoSanguineo
            // 
            cmbTipoSanguineo.FormattingEnabled = true;
            cmbTipoSanguineo.Location = new Point(251, 614);
            cmbTipoSanguineo.Name = "cmbTipoSanguineo";
            cmbTipoSanguineo.Size = new Size(64, 28);
            cmbTipoSanguineo.TabIndex = 67;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(251, 522);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(268, 27);
            dtpFechaNacimiento.TabIndex = 66;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(251, 476);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(151, 27);
            txtDni.TabIndex = 65;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(251, 563);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(201, 27);
            txtDireccion.TabIndex = 64;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(184, 483);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 63;
            lblDni.Text = "DNI:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(70, 522);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(152, 20);
            lblFechaNacimiento.TabIndex = 62;
            lblFechaNacimiento.Text = "Fecha de Nacimiento:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(147, 566);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 61;
            lblDireccion.Text = "Dirección:";
            // 
            // lblTipoSanguineo
            // 
            lblTipoSanguineo.AutoSize = true;
            lblTipoSanguineo.Location = new Point(106, 614);
            lblTipoSanguineo.Name = "lblTipoSanguineo";
            lblTipoSanguineo.Size = new Size(116, 20);
            lblTipoSanguineo.TabIndex = 60;
            lblTipoSanguineo.Text = "Tipo Sanguíneo:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(292, 749);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 44);
            btnGuardar.TabIndex = 59;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(480, 749);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(132, 44);
            btnVolver.TabIndex = 58;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormGestionarDatosPacienteVISTASUPERIOR
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(949, 816);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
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
            Controls.Add(lblUsuarioPaciente);
            Controls.Add(lblPacienteSeleccionado);
            Controls.Add(dgvPacientes);
            Controls.Add(lblOpcional);
            Controls.Add(lblHistorial);
            Controls.Add(txtHistorial);
            Controls.Add(grbObraSocial);
            Controls.Add(cmbTipoSanguineo);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtDni);
            Controls.Add(txtDireccion);
            Controls.Add(lblDni);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(lblDireccion);
            Controls.Add(lblTipoSanguineo);
            Controls.Add(btnGuardar);
            Controls.Add(btnVolver);
            Name = "FormGestionarDatosPacienteVISTASUPERIOR";
            Text = "Gestionar Datos de Paciente";
            Load += FormModificarDatosPacienteVISTASUPERIOR_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            grbObraSocial.ResumeLayout(false);
            grbObraSocial.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEstado;
        private Label lblEstado;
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
        private Label lblUsuarioPaciente;
        private Label lblPacienteSeleccionado;
        private DataGridView dgvPacientes;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Label lblOpcional;
        private Label lblHistorial;
        private TextBox txtHistorial;
        private GroupBox grbObraSocial;
        private Label lblPlan;
        private ComboBox cmbEmpresa;
        private Label lblEmpresa;
        private ComboBox cmbTipoSanguineo;
        private DateTimePicker dtpFechaNacimiento;
        private TextBox txtDni;
        private TextBox txtDireccion;
        private Label lblDni;
        private Label lblFechaNacimiento;
        private Label lblDireccion;
        private Label lblTipoSanguineo;
        private Button btnGuardar;
        private Button btnVolver;
        private ComboBox cmbPlan;
    }
}