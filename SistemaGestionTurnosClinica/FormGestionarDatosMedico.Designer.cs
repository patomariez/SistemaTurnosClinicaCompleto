namespace SistemaGestionTurnosClinica
{
    partial class FormRegistrarDatosMedico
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
            lblUsuarioMedicoSeleccionado = new Label();
            lblMedicoSeleccionado = new Label();
            dgvMedicos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            txtMatricula = new TextBox();
            lblMatricula = new Label();
            lblEspecialidades = new Label();
            btnRegistrar = new Button();
            btnVolver = new Button();
            clbEspecialidades = new CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            SuspendLayout();
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(146, 97);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 88;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(64, 100);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 87;
            lblEstado.Text = "Estado:";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(753, 78);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(125, 47);
            btnTodos.TabIndex = 86;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(753, 8);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(126, 45);
            btnFiltrar.TabIndex = 85;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(375, 58);
            txtTelefono.MaxLength = 13;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 84;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(146, 55);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 83;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(146, 14);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 82;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(375, 17);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 81;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(614, 62);
            txtUsuario.MaxLength = 20;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 80;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(47, 17);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 79;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(45, 58);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 78;
            lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(294, 62);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 77;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(328, 17);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 76;
            lblMail.Text = "Mail:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(546, 65);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 75;
            lblUsuario.Text = "Usuario:";
            // 
            // lblUsuarioMedicoSeleccionado
            // 
            lblUsuarioMedicoSeleccionado.AutoSize = true;
            lblUsuarioMedicoSeleccionado.Location = new Point(354, 370);
            lblUsuarioMedicoSeleccionado.Name = "lblUsuarioMedicoSeleccionado";
            lblUsuarioMedicoSeleccionado.Size = new Size(237, 20);
            lblUsuarioMedicoSeleccionado.TabIndex = 74;
            lblUsuarioMedicoSeleccionado.Text = "(usuario del médico seleccionado)";
            // 
            // lblMedicoSeleccionado
            // 
            lblMedicoSeleccionado.AutoSize = true;
            lblMedicoSeleccionado.Location = new Point(184, 370);
            lblMedicoSeleccionado.Name = "lblMedicoSeleccionado";
            lblMedicoSeleccionado.Size = new Size(155, 20);
            lblMedicoSeleccionado.TabIndex = 73;
            lblMedicoSeleccionado.Text = "Médico Seleccionado:";
            // 
            // dgvMedicos
            // 
            dgvMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dgvMedicos.Location = new Point(12, 157);
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.RowHeadersWidth = 51;
            dgvMedicos.Size = new Size(925, 188);
            dgvMedicos.TabIndex = 72;
            dgvMedicos.CellClick += dgvMedicos_CellClick;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Usuario";
            Column1.HeaderText = "Usuario";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Nombre";
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Apellido";
            Column3.HeaderText = "Apellido";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Telefono";
            Column4.HeaderText = "Telefono";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.DataPropertyName = "Email";
            Column5.HeaderText = "Email";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.DataPropertyName = "Estado";
            Column6.HeaderText = "Estado";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(184, 425);
            txtMatricula.MaxLength = 9;
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(151, 27);
            txtMatricula.TabIndex = 65;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(104, 428);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 63;
            lblMatricula.Text = "Matrícula:";
            // 
            // lblEspecialidades
            // 
            lblEspecialidades.AutoSize = true;
            lblEspecialidades.Location = new Point(425, 428);
            lblEspecialidades.Name = "lblEspecialidades";
            lblEspecialidades.Size = new Size(116, 20);
            lblEspecialidades.TabIndex = 60;
            lblEspecialidades.Text = "Especialidad/es:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(269, 557);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(132, 44);
            btnRegistrar.TabIndex = 59;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(457, 557);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(132, 44);
            btnVolver.TabIndex = 58;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // clbEspecialidades
            // 
            clbEspecialidades.FormattingEnabled = true;
            clbEspecialidades.Items.AddRange(new object[] { "Cardiología", "Traumatología", "Cirugía" });
            clbEspecialidades.Location = new Point(564, 425);
            clbEspecialidades.Name = "clbEspecialidades";
            clbEspecialidades.Size = new Size(150, 114);
            clbEspecialidades.TabIndex = 89;
            // 
            // FormRegistrarDatosMedico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(952, 625);
            Controls.Add(clbEspecialidades);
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
            Controls.Add(lblUsuarioMedicoSeleccionado);
            Controls.Add(lblMedicoSeleccionado);
            Controls.Add(dgvMedicos);
            Controls.Add(txtMatricula);
            Controls.Add(lblMatricula);
            Controls.Add(lblEspecialidades);
            Controls.Add(btnRegistrar);
            Controls.Add(btnVolver);
            Name = "FormRegistrarDatosMedico";
            Text = "Gestionar Datos de Medico";
            Load += FormRegistrarDatosMedico_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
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
        private Label lblUsuarioMedicoSeleccionado;
        private Label lblMedicoSeleccionado;
        private DataGridView dgvMedicos;
        private TextBox txtMatricula;
        private Label lblMatricula;
        private Label lblEspecialidades;
        private Button btnRegistrar;
        private Button btnVolver;
        private CheckedListBox clbEspecialidades;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
    }
}