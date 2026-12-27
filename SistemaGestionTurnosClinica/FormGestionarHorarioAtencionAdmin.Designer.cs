namespace Vista
{
    partial class FormGestionarHorarioAtencionAdmin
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
            dtpHoraFin = new DateTimePicker();
            cmbDia = new ComboBox();
            numDuracionTurno = new NumericUpDown();
            dtpHoraInicio = new DateTimePicker();
            lblDuracion = new Label();
            lblHoraFin = new Label();
            lblHoraInicio = new Label();
            lblDia = new Label();
            dgvHorarios = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            btnVolver = new Button();
            btnEliminar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).BeginInit();
            SuspendLayout();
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
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1007, 365);
            panel1.TabIndex = 155;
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
            panel2.Controls.Add(numDuracionTurno);
            panel2.Controls.Add(dtpHoraInicio);
            panel2.Controls.Add(lblDuracion);
            panel2.Controls.Add(lblHoraFin);
            panel2.Controls.Add(lblHoraInicio);
            panel2.Controls.Add(lblDia);
            panel2.Controls.Add(dgvHorarios);
            panel2.Location = new Point(12, 383);
            panel2.Name = "panel2";
            panel2.Size = new Size(1007, 329);
            panel2.TabIndex = 156;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(812, 230);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(74, 27);
            dtpHoraFin.TabIndex = 155;
            // 
            // cmbDia
            // 
            cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDia.FormattingEnabled = true;
            cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia.Location = new Point(735, 55);
            cmbDia.Name = "cmbDia";
            cmbDia.Size = new Size(151, 28);
            cmbDia.TabIndex = 154;
            // 
            // numDuracionTurno
            // 
            numDuracionTurno.Location = new Point(834, 111);
            numDuracionTurno.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            numDuracionTurno.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuracionTurno.Name = "numDuracionTurno";
            numDuracionTurno.Size = new Size(52, 27);
            numDuracionTurno.TabIndex = 161;
            numDuracionTurno.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(812, 169);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(74, 27);
            dtpHoraInicio.TabIndex = 156;
            dtpHoraInicio.Value = new DateTime(2026, 4, 24, 13, 59, 0, 0);
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(651, 113);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(177, 20);
            lblDuracion.TabIndex = 160;
            lblDuracion.Text = "Duración de turnos (min):";
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(738, 235);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 157;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(721, 174);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(85, 20);
            lblHoraInicio.TabIndex = 158;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(694, 58);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(35, 20);
            lblDia.TabIndex = 159;
            lblDia.Text = "Día:";
            // 
            // dgvHorarios
            // 
            dgvHorarios.AllowUserToAddRows = false;
            dgvHorarios.AllowUserToDeleteRows = false;
            dgvHorarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorarios.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvHorarios.Location = new Point(12, 16);
            dgvHorarios.Name = "dgvHorarios";
            dgvHorarios.ReadOnly = true;
            dgvHorarios.RowHeadersWidth = 51;
            dgvHorarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHorarios.Size = new Size(593, 292);
            dgvHorarios.TabIndex = 0;
            dgvHorarios.CellClick += dgvHorarios_CellClick;
            dgvHorarios.CellFormatting += dgvHorarios_CellFormatting;
            // 
            // Column1
            // 
            Column1.HeaderText = "Día";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Hora Inicio";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Hora Fin";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Duración (min)";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(263, 723);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(127, 38);
            btnGuardar.TabIndex = 157;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(771, 723);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(127, 38);
            btnVolver.TabIndex = 158;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(428, 723);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 38);
            btnEliminar.TabIndex = 159;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FormGestionarHorarioAtencionAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 773);
            Controls.Add(btnEliminar);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormGestionarHorarioAtencionAdmin";
            Text = "Gestionar Horarios de Atención Admin";
            Load += FormGestionarHorarioAtencionAdmin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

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
        private DataGridView dgvHorarios;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DateTimePicker dtpHoraFin;
        private ComboBox cmbDia;
        private NumericUpDown numDuracionTurno;
        private DateTimePicker dtpHoraInicio;
        private Label lblDuracion;
        private Label lblHoraFin;
        private Label lblHoraInicio;
        private Label lblDia;
        private Button btnGuardar;
        private Button btnVolver;
        private Button btnEliminar;
    }
}