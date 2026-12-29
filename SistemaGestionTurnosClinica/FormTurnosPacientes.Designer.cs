namespace SistemaGestionTurnosClinica
{
    partial class FormTurnosPacientes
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
            btnReprogramarTurno = new Button();
            dgvTurnos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnConfirmarTurno = new Button();
            grbTurnos = new GroupBox();
            panel1 = new Panel();
            btnBuscar = new Button();
            dtpFechaDesde = new DateTimePicker();
            btnLimpiar = new Button();
            dtpFechaHasta = new DateTimePicker();
            lblFechaHasta = new Label();
            lblFechaDesde = new Label();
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
            btnRegistrarCheckIn = new Button();
            btnCancelarTurno = new Button();
            btnRetiradoSinAtencion = new Button();
            txtDni = new TextBox();
            lblDni = new Label();
            Column5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            grbTurnos.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(875, 718);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(152, 47);
            btnVolver.TabIndex = 16;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnReprogramarTurno
            // 
            btnReprogramarTurno.Location = new Point(21, 656);
            btnReprogramarTurno.Name = "btnReprogramarTurno";
            btnReprogramarTurno.Size = new Size(182, 47);
            btnReprogramarTurno.TabIndex = 15;
            btnReprogramarTurno.Text = "Reprogramar Turno";
            btnReprogramarTurno.UseVisualStyleBackColor = true;
            btnReprogramarTurno.Click += btnReprogramarTurno_Click;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AllowUserToAddRows = false;
            dgvTurnos.AllowUserToDeleteRows = false;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvTurnos.Location = new Point(22, 92);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(988, 188);
            dgvTurnos.TabIndex = 14;
            dgvTurnos.CellClick += dgvTurnos_CellClick;
            dgvTurnos.CellFormatting += dgvTurnos_CellFormatting;
            // 
            // Column1
            // 
            Column1.HeaderText = "Fecha";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Hora";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Médico";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Especialidad";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Location = new Point(209, 656);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(182, 47);
            btnConfirmarTurno.TabIndex = 138;
            btnConfirmarTurno.Text = "Confirmar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // grbTurnos
            // 
            grbTurnos.Controls.Add(dgvTurnos);
            grbTurnos.Controls.Add(panel1);
            grbTurnos.Location = new Point(10, 351);
            grbTurnos.Name = "grbTurnos";
            grbTurnos.Size = new Size(1023, 288);
            grbTurnos.TabIndex = 140;
            grbTurnos.TabStop = false;
            grbTurnos.Text = "Gestión de Turnos del Paciente";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(btnBuscar);
            panel1.Controls.Add(dtpFechaDesde);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(dtpFechaHasta);
            panel1.Controls.Add(lblFechaHasta);
            panel1.Controls.Add(lblFechaDesde);
            panel1.Location = new Point(10, 26);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 262);
            panel1.TabIndex = 15;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuscar.Location = new Point(749, 16);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Format = DateTimePickerFormat.Short;
            dtpFechaDesde.Location = new Point(113, 18);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(128, 27);
            dtpFechaDesde.TabIndex = 0;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiar.Location = new Point(875, 16);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Format = DateTimePickerFormat.Short;
            dtpFechaHasta.Location = new Point(369, 18);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(128, 27);
            dtpFechaHasta.TabIndex = 1;
            // 
            // lblFechaHasta
            // 
            lblFechaHasta.AutoSize = true;
            lblFechaHasta.Location = new Point(274, 23);
            lblFechaHasta.Name = "lblFechaHasta";
            lblFechaHasta.Size = new Size(89, 20);
            lblFechaHasta.TabIndex = 3;
            lblFechaHasta.Text = "Fecha hasta:";
            // 
            // lblFechaDesde
            // 
            lblFechaDesde.AutoSize = true;
            lblFechaDesde.Location = new Point(13, 23);
            lblFechaDesde.Name = "lblFechaDesde";
            lblFechaDesde.Size = new Size(94, 20);
            lblFechaDesde.TabIndex = 4;
            lblFechaDesde.Text = "Fecha desde:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(txtDni);
            panel2.Controls.Add(lblDni);
            panel2.Controls.Add(lblNombreCompletoPaciente);
            panel2.Controls.Add(lblPacienteSeleccionado);
            panel2.Controls.Add(txtTelefono);
            panel2.Controls.Add(txtMail);
            panel2.Controls.Add(dgvPacientes);
            panel2.Controls.Add(btnTodos);
            panel2.Controls.Add(lblUsuario);
            panel2.Controls.Add(btnFiltrar);
            panel2.Controls.Add(lblMail);
            panel2.Controls.Add(lblTelefono);
            panel2.Controls.Add(lblApellido);
            panel2.Controls.Add(txtApellido);
            panel2.Controls.Add(lblNombre);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtUsuario);
            panel2.Location = new Point(20, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1007, 335);
            panel2.TabIndex = 141;
            // 
            // lblNombreCompletoPaciente
            // 
            lblNombreCompletoPaciente.AutoSize = true;
            lblNombreCompletoPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombreCompletoPaciente.Location = new Point(446, 305);
            lblNombreCompletoPaciente.Name = "lblNombreCompletoPaciente";
            lblNombreCompletoPaciente.Size = new Size(0, 20);
            lblNombreCompletoPaciente.TabIndex = 127;
            // 
            // lblPacienteSeleccionado
            // 
            lblPacienteSeleccionado.AutoSize = true;
            lblPacienteSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPacienteSeleccionado.Location = new Point(274, 305);
            lblPacienteSeleccionado.Name = "lblPacienteSeleccionado";
            lblPacienteSeleccionado.Size = new Size(166, 20);
            lblPacienteSeleccionado.TabIndex = 126;
            lblPacienteSeleccionado.Text = "Paciente Seleccionado:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(89, 67);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 121;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(304, 63);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 118;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column5, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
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
            lblMail.Location = new Point(257, 63);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 113;
            lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(8, 70);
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
            // btnRegistrarCheckIn
            // 
            btnRegistrarCheckIn.Location = new Point(397, 656);
            btnRegistrarCheckIn.Name = "btnRegistrarCheckIn";
            btnRegistrarCheckIn.Size = new Size(181, 47);
            btnRegistrarCheckIn.TabIndex = 142;
            btnRegistrarCheckIn.Text = "Registrar Check-In";
            btnRegistrarCheckIn.UseVisualStyleBackColor = true;
            btnRegistrarCheckIn.Click += btnRegistrarCheckIn_Click;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Location = new Point(21, 718);
            btnCancelarTurno.Name = "btnCancelarTurno";
            btnCancelarTurno.Size = new Size(182, 47);
            btnCancelarTurno.TabIndex = 143;
            btnCancelarTurno.Text = "Cancelar Turno";
            btnCancelarTurno.UseVisualStyleBackColor = true;
            btnCancelarTurno.Click += btnCancelarTurno_Click;
            // 
            // btnRetiradoSinAtencion
            // 
            btnRetiradoSinAtencion.Location = new Point(589, 656);
            btnRetiradoSinAtencion.Name = "btnRetiradoSinAtencion";
            btnRetiradoSinAtencion.Size = new Size(181, 47);
            btnRetiradoSinAtencion.TabIndex = 144;
            btnRetiradoSinAtencion.Text = "Retirado Sin Atención";
            btnRetiradoSinAtencion.UseVisualStyleBackColor = true;
            btnRetiradoSinAtencion.Click += btnRetiradoSinAtencion_Click;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(611, 67);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(151, 27);
            txtDni.TabIndex = 129;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(567, 74);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 128;
            lblDni.Text = "DNI:";
            // 
            // Column5
            // 
            Column5.HeaderText = "DNI";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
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
            // FormTurnosPacientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1036, 777);
            Controls.Add(btnRetiradoSinAtencion);
            Controls.Add(btnCancelarTurno);
            Controls.Add(btnRegistrarCheckIn);
            Controls.Add(panel2);
            Controls.Add(grbTurnos);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(btnVolver);
            Controls.Add(btnReprogramarTurno);
            MaximizeBox = false;
            Name = "FormTurnosPacientes";
            Text = "Turnos de Pacientes";
            Load += FormTurnosPacientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            grbTurnos.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnVolver;
        private Button btnReprogramarTurno;
        private DataGridView dgvTurnos;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnConfirmarTurno;
        private GroupBox grbTurnos;
        private Panel panel1;
        private Button btnLimpiar;
        private DateTimePicker dtpFechaDesde;
        private DateTimePicker dtpFechaHasta;
        private Label lblFechaHasta;
        private Label lblFechaDesde;
        private Button btnBuscar;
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
        private Button btnRegistrarCheckIn;
        private Button btnCancelarTurno;
        private Button btnRetiradoSinAtencion;
        private TextBox txtDni;
        private Label lblDni;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    }
}