namespace Vista
{
    partial class FormRegistrarHorarioAtencionAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            numDuracionTurno = new NumericUpDown();
            lblDuracion = new Label();
            btnVolver = new Button();
            lblDia = new Label();
            lblHoraInicio = new Label();
            lblHoraFin = new Label();
            dtpHoraInicio = new DateTimePicker();
            dtpHoraFin = new DateTimePicker();
            cmbDia = new ComboBox();
            btnRegistrar = new Button();
            panel1 = new Panel();
            lblUsuarioMedico = new Label();
            lblMedicoSeleccionado = new Label();
            txtTelefono = new TextBox();
            txtMail = new TextBox();
            dgvMedicos = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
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
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // numDuracionTurno
            // 
            numDuracionTurno.Location = new Point(340, 74);
            numDuracionTurno.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            numDuracionTurno.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuracionTurno.Name = "numDuracionTurno";
            numDuracionTurno.Size = new Size(52, 27);
            numDuracionTurno.TabIndex = 153;
            numDuracionTurno.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(157, 76);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(177, 20);
            lblDuracion.TabIndex = 152;
            lblDuracion.Text = "Duración de turnos (min):";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(560, 135);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(139, 37);
            btnVolver.TabIndex = 151;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(187, 21);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(35, 20);
            lblDia.TabIndex = 150;
            lblDia.Text = "Día:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(488, 21);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(85, 20);
            lblHoraInicio.TabIndex = 149;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(505, 74);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 148;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(592, 16);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(151, 27);
            dtpHoraInicio.TabIndex = 147;
            dtpHoraInicio.Value = new DateTime(2026, 4, 24, 13, 59, 0, 0);
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(592, 74);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(149, 27);
            dtpHoraFin.TabIndex = 146;
            // 
            // cmbDia
            // 
            cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDia.FormattingEnabled = true;
            cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia.Location = new Point(241, 18);
            cmbDia.Name = "cmbDia";
            cmbDia.Size = new Size(151, 28);
            cmbDia.TabIndex = 145;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(292, 135);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(139, 37);
            btnRegistrar.TabIndex = 144;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(lblUsuarioMedico);
            panel1.Controls.Add(lblMedicoSeleccionado);
            panel1.Controls.Add(txtTelefono);
            panel1.Controls.Add(txtMail);
            panel1.Controls.Add(dgvMedicos);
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
            panel1.Location = new Point(6, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 365);
            panel1.TabIndex = 154;
            // 
            // lblUsuarioMedico
            // 
            lblUsuarioMedico.AutoSize = true;
            lblUsuarioMedico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuarioMedico.Location = new Point(406, 335);
            lblUsuarioMedico.Name = "lblUsuarioMedico";
            lblUsuarioMedico.Size = new Size(0, 20);
            lblUsuarioMedico.TabIndex = 127;
            // 
            // lblMedicoSeleccionado
            // 
            lblMedicoSeleccionado.AutoSize = true;
            lblMedicoSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMedicoSeleccionado.Location = new Point(251, 335);
            lblMedicoSeleccionado.Name = "lblMedicoSeleccionado";
            lblMedicoSeleccionado.Size = new Size(158, 20);
            lblMedicoSeleccionado.TabIndex = 126;
            lblMedicoSeleccionado.Text = "Médico Seleccionado:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(549, 63);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 121;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(279, 105);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 118;
            // 
            // dgvMedicos
            // 
            dgvMedicos.AllowUserToAddRows = false;
            dgvMedicos.AllowUserToDeleteRows = false;
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvMedicos.Location = new Point(12, 144);
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.ReadOnly = true;
            dgvMedicos.RowHeadersWidth = 51;
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.Size = new Size(988, 188);
            dgvMedicos.TabIndex = 18;
            dgvMedicos.CellClick += dgvMedicos_CellClick;
            dgvMedicos.CellFormatting += dgvMedicos_CellFormatting;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Usuario";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Nombre";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Apellido";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Teléfono";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Email";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 125;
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
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(481, 24);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 112;
            lblUsuario.Text = "Usuario:";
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
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(232, 105);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 113;
            lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(468, 66);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 114;
            lblTelefono.Text = "Teléfono:";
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
            // txtApellido
            // 
            txtApellido.Location = new Point(149, 62);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 120;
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
            // txtNombre
            // 
            txtNombre.Location = new Point(149, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 119;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(549, 21);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 117;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(dtpHoraFin);
            panel2.Controls.Add(cmbDia);
            panel2.Controls.Add(btnVolver);
            panel2.Controls.Add(btnRegistrar);
            panel2.Controls.Add(numDuracionTurno);
            panel2.Controls.Add(dtpHoraInicio);
            panel2.Controls.Add(lblDuracion);
            panel2.Controls.Add(lblHoraFin);
            panel2.Controls.Add(lblHoraInicio);
            panel2.Controls.Add(lblDia);
            panel2.Location = new Point(6, 381);
            panel2.Name = "panel2";
            panel2.Size = new Size(1007, 195);
            panel2.TabIndex = 155;
            // 
            // FormRegistrarHorarioAtencionAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 586);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormRegistrarHorarioAtencionAdmin";
            Tag = "Form Registrar Horarios Admin";
            Text = "Registrar Horario de Atencion Admin";
            Load += FormRegistrarHorarioAtencionAdmin_Load;
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private NumericUpDown numDuracionTurno;
        private Label lblDuracion;
        private Button btnVolver;
        private Label lblDia;
        private Label lblHoraInicio;
        private Label lblHoraFin;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpHoraFin;
        private ComboBox cmbDia;
        private Button btnRegistrar;
        private Panel panel1;
        private Label lblUsuarioMedico;
        private Label lblMedicoSeleccionado;
        private TextBox txtTelefono;
        private TextBox txtMail;
        private DataGridView dgvMedicos;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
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
        private Panel panel2;
    }
}