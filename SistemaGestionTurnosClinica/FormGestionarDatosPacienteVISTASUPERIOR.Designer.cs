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
            lblOpcional = new Label();
            lblHistorial = new Label();
            txtHistorial = new TextBox();
            grbObraSocial = new GroupBox();
            cmbPlan = new ComboBox();
            lblTipoSanguineo = new Label();
            lblPlan = new Label();
            lblEmpresa = new Label();
            cmbEmpresa = new ComboBox();
            cmbTipoSanguineo = new ComboBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtDni = new TextBox();
            txtDireccion = new TextBox();
            lblDni = new Label();
            lblFechaNacimiento = new Label();
            lblDireccion = new Label();
            btnGuardar = new Button();
            btnVolver = new Button();
            panel2 = new Panel();
            lblNombreCompletoPaciente = new Label();
            lblPacienteSeleccionado = new Label();
            txtTelefono = new TextBox();
            txtMail = new TextBox();
            dgvPacientes = new DataGridView();
            btnTodos = new Button();
            lblUsuario = new Label();
            btnFiltrar = new Button();
            lblMail = new Label();
            lblTelefono = new Label();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            txtUsuario = new TextBox();
            panel1 = new Panel();
            grbDatosContacto = new GroupBox();
            lblTelefonoEdit = new Label();
            lblMailEdit = new Label();
            txtMailEdit = new TextBox();
            txtTelefonoEdit = new TextBox();
            Column1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            grbObraSocial.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            panel1.SuspendLayout();
            grbDatosContacto.SuspendLayout();
            SuspendLayout();
            // 
            // lblOpcional
            // 
            lblOpcional.AutoSize = true;
            lblOpcional.Location = new Point(276, 220);
            lblOpcional.Name = "lblOpcional";
            lblOpcional.Size = new Size(79, 20);
            lblOpcional.TabIndex = 71;
            lblOpcional.Text = "(Opcional)";
            // 
            // lblHistorial
            // 
            lblHistorial.AutoSize = true;
            lblHistorial.Location = new Point(21, 193);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(155, 20);
            lblHistorial.TabIndex = 70;
            lblHistorial.Text = "Aclaraciones Médicas:";
            // 
            // txtHistorial
            // 
            txtHistorial.Location = new Point(182, 190);
            txtHistorial.Name = "txtHistorial";
            txtHistorial.Size = new Size(268, 27);
            txtHistorial.TabIndex = 69;
            // 
            // grbObraSocial
            // 
            grbObraSocial.Controls.Add(txtHistorial);
            grbObraSocial.Controls.Add(cmbPlan);
            grbObraSocial.Controls.Add(lblOpcional);
            grbObraSocial.Controls.Add(lblTipoSanguineo);
            grbObraSocial.Controls.Add(lblPlan);
            grbObraSocial.Controls.Add(lblHistorial);
            grbObraSocial.Controls.Add(lblEmpresa);
            grbObraSocial.Controls.Add(cmbEmpresa);
            grbObraSocial.Controls.Add(cmbTipoSanguineo);
            grbObraSocial.Location = new Point(516, 22);
            grbObraSocial.Name = "grbObraSocial";
            grbObraSocial.Size = new Size(465, 251);
            grbObraSocial.TabIndex = 68;
            grbObraSocial.TabStop = false;
            grbObraSocial.Text = "Datos Clínicos";
            // 
            // cmbPlan
            // 
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(182, 136);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(151, 28);
            cmbPlan.TabIndex = 16;
            // 
            // lblTipoSanguineo
            // 
            lblTipoSanguineo.AutoSize = true;
            lblTipoSanguineo.Location = new Point(60, 44);
            lblTipoSanguineo.Name = "lblTipoSanguineo";
            lblTipoSanguineo.Size = new Size(116, 20);
            lblTipoSanguineo.TabIndex = 60;
            lblTipoSanguineo.Text = "Tipo Sanguíneo:";
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(136, 139);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(40, 20);
            lblPlan.TabIndex = 15;
            lblPlan.Text = "Plan:";
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(16, 84);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(160, 20);
            lblEmpresa.TabIndex = 14;
            lblEmpresa.Text = "Empresa (Obra Social):";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(182, 84);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 11;
            cmbEmpresa.SelectedIndexChanged += cmbEmpresa_SelectedIndexChanged;
            // 
            // cmbTipoSanguineo
            // 
            cmbTipoSanguineo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoSanguineo.FormattingEnabled = true;
            cmbTipoSanguineo.Location = new Point(182, 36);
            cmbTipoSanguineo.Name = "cmbTipoSanguineo";
            cmbTipoSanguineo.Size = new Size(64, 28);
            cmbTipoSanguineo.TabIndex = 67;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(176, 44);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(106, 27);
            dtpFechaNacimiento.TabIndex = 66;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(611, 71);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(151, 27);
            txtDni.TabIndex = 65;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(176, 204);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(201, 27);
            txtDireccion.TabIndex = 64;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(567, 78);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 63;
            lblDni.Text = "DNI:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(18, 49);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(152, 20);
            lblFechaNacimiento.TabIndex = 62;
            lblFechaNacimiento.Text = "Fecha de Nacimiento:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(95, 207);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 61;
            lblDireccion.Text = "Dirección:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(322, 691);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 35);
            btnGuardar.TabIndex = 59;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(510, 691);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(132, 35);
            btnVolver.TabIndex = 58;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(lblNombreCompletoPaciente);
            panel2.Controls.Add(lblPacienteSeleccionado);
            panel2.Controls.Add(txtTelefono);
            panel2.Controls.Add(txtMail);
            panel2.Controls.Add(txtDni);
            panel2.Controls.Add(dgvPacientes);
            panel2.Controls.Add(btnTodos);
            panel2.Controls.Add(lblUsuario);
            panel2.Controls.Add(btnFiltrar);
            panel2.Controls.Add(lblDni);
            panel2.Controls.Add(lblMail);
            panel2.Controls.Add(lblTelefono);
            panel2.Controls.Add(lblApellido);
            panel2.Controls.Add(txtApellido);
            panel2.Controls.Add(lblNombre);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtUsuario);
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(1007, 335);
            panel2.TabIndex = 142;
            // 
            // lblNombreCompletoPaciente
            // 
            lblNombreCompletoPaciente.AutoSize = true;
            lblNombreCompletoPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombreCompletoPaciente.Location = new Point(476, 305);
            lblNombreCompletoPaciente.Name = "lblNombreCompletoPaciente";
            lblNombreCompletoPaciente.Size = new Size(0, 20);
            lblNombreCompletoPaciente.TabIndex = 127;
            // 
            // lblPacienteSeleccionado
            // 
            lblPacienteSeleccionado.AutoSize = true;
            lblPacienteSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPacienteSeleccionado.Location = new Point(304, 305);
            lblPacienteSeleccionado.Name = "lblPacienteSeleccionado";
            lblPacienteSeleccionado.Size = new Size(166, 20);
            lblPacienteSeleccionado.TabIndex = 126;
            lblPacienteSeleccionado.Text = "Paciente Seleccionado:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(89, 74);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 121;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(292, 74);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 118;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column1, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvPacientes.Location = new Point(12, 114);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.Size = new Size(988, 188);
            dgvPacientes.TabIndex = 18;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            dgvPacientes.CellFormatting += dgvPacientes_CellFormatting;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(875, 12);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(125, 47);
            btnTodos.TabIndex = 123;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(479, 21);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 112;
            lblUsuario.Text = "Usuario:";
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(717, 13);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(126, 45);
            btnFiltrar.TabIndex = 122;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(245, 77);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 113;
            lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(8, 77);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 114;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(241, 25);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 115;
            lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(316, 19);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 120;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(16, 26);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 116;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(89, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 119;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(547, 18);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 117;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(grbDatosContacto);
            panel1.Controls.Add(grbObraSocial);
            panel1.Location = new Point(12, 370);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 305);
            panel1.TabIndex = 143;
            // 
            // grbDatosContacto
            // 
            grbDatosContacto.Controls.Add(lblTelefonoEdit);
            grbDatosContacto.Controls.Add(lblMailEdit);
            grbDatosContacto.Controls.Add(txtMailEdit);
            grbDatosContacto.Controls.Add(txtTelefonoEdit);
            grbDatosContacto.Controls.Add(dtpFechaNacimiento);
            grbDatosContacto.Controls.Add(lblDireccion);
            grbDatosContacto.Controls.Add(txtDireccion);
            grbDatosContacto.Controls.Add(lblFechaNacimiento);
            grbDatosContacto.Location = new Point(9, 22);
            grbDatosContacto.Name = "grbDatosContacto";
            grbDatosContacto.Size = new Size(432, 251);
            grbDatosContacto.TabIndex = 69;
            grbDatosContacto.TabStop = false;
            grbDatosContacto.Text = "Datos de Contacto";
            // 
            // lblTelefonoEdit
            // 
            lblTelefonoEdit.AutoSize = true;
            lblTelefonoEdit.Location = new Point(100, 156);
            lblTelefonoEdit.Name = "lblTelefonoEdit";
            lblTelefonoEdit.Size = new Size(70, 20);
            lblTelefonoEdit.TabIndex = 70;
            lblTelefonoEdit.Text = "Teléfono:";
            // 
            // lblMailEdit
            // 
            lblMailEdit.AutoSize = true;
            lblMailEdit.Location = new Point(57, 102);
            lblMailEdit.Name = "lblMailEdit";
            lblMailEdit.Size = new Size(113, 20);
            lblMailEdit.TabIndex = 69;
            lblMailEdit.Text = "Mail (opcional):";
            // 
            // txtMailEdit
            // 
            txtMailEdit.Location = new Point(176, 99);
            txtMailEdit.Name = "txtMailEdit";
            txtMailEdit.Size = new Size(201, 27);
            txtMailEdit.TabIndex = 68;
            // 
            // txtTelefonoEdit
            // 
            txtTelefonoEdit.Location = new Point(176, 153);
            txtTelefonoEdit.Name = "txtTelefonoEdit";
            txtTelefonoEdit.Size = new Size(201, 27);
            txtTelefonoEdit.TabIndex = 67;
            // 
            // Column1
            // 
            Column1.HeaderText = "DNI";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Usuario";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Nombre";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Apellido";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Teléfono";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Email";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.Width = 125;
            // 
            // FormGestionarDatosPacienteVISTASUPERIOR
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1024, 738);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(btnGuardar);
            Controls.Add(btnVolver);
            MaximizeBox = false;
            Name = "FormGestionarDatosPacienteVISTASUPERIOR";
            Text = "Gestionar Datos de Paciente";
            Load += FormModificarDatosPacienteVISTASUPERIOR_Load;
            grbObraSocial.ResumeLayout(false);
            grbObraSocial.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            panel1.ResumeLayout(false);
            grbDatosContacto.ResumeLayout(false);
            grbDatosContacto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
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
        private Panel panel2;
        private Label lblNombreCompletoPaciente;
        private Label lblPacienteSeleccionado;
        private TextBox txtTelefono;
        private TextBox txtMail;
        private DataGridView dgvPacientes;
        private Button btnTodos;
        private Label lblUsuario;
        private Button btnFiltrar;
        private Label lblMail;
        private Label lblTelefono;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblNombre;
        private TextBox txtNombre;
        private TextBox txtUsuario;
        private Panel panel1;
        private GroupBox grbDatosContacto;
        private Label lblTelefonoEdit;
        private Label lblMailEdit;
        private TextBox txtMailEdit;
        private TextBox txtTelefonoEdit;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    }
}