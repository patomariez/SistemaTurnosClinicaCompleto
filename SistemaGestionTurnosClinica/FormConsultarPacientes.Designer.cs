namespace SistemaGestionTurnosClinica
{
    partial class FormConsultarPacientes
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
            btnBuscar = new Button();
            lblBusquedaRapida = new Label();
            txtBusquedaRapida = new TextBox();
            dgvPacientes = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            UsuarioId = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            lblResultadosBusqueda = new Label();
            grbFicha = new GroupBox();
            lblPlanCompletar = new Label();
            lblEmpresaCompletar = new Label();
            lblEmailCompletar = new Label();
            lblTelefonoCompletar = new Label();
            lblTipoSangreCompletar = new Label();
            lblFechaNacimientoCompletar = new Label();
            lblDniCompletar = new Label();
            lblNombreCompletar = new Label();
            lblPlan = new Label();
            lblEmail = new Label();
            lblObraSocial = new Label();
            lblNombre = new Label();
            lblDni = new Label();
            lblFechaNacimiento = new Label();
            lblTipoSangre = new Label();
            lblTelefono = new Label();
            btnVolver = new Button();
            btnLimpiar = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            grbFicha.SuspendLayout();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(560, 39);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblBusquedaRapida
            // 
            lblBusquedaRapida.AutoSize = true;
            lblBusquedaRapida.Location = new Point(28, 9);
            lblBusquedaRapida.Name = "lblBusquedaRapida";
            lblBusquedaRapida.Size = new Size(124, 20);
            lblBusquedaRapida.TabIndex = 1;
            lblBusquedaRapida.Text = "Búsqueda rápida:";
            // 
            // txtBusquedaRapida
            // 
            txtBusquedaRapida.Location = new Point(81, 40);
            txtBusquedaRapida.Name = "txtBusquedaRapida";
            txtBusquedaRapida.Size = new Size(265, 27);
            txtBusquedaRapida.TabIndex = 2;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, UsuarioId, Column5 });
            dgvPacientes.Location = new Point(12, 104);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.Size = new Size(899, 188);
            dgvPacientes.TabIndex = 3;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            dgvPacientes.CellFormatting += dgvPacientes_CellFormatting;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "DNI";
            Column1.HeaderText = "DNI";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Usuario";
            Column2.HeaderText = "Usuario";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Nombre";
            Column3.HeaderText = "Nombre";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Apellido";
            Column4.HeaderText = "Apellido";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // UsuarioId
            // 
            UsuarioId.DataPropertyName = "UsuarioId";
            UsuarioId.HeaderText = "UsuarioId";
            UsuarioId.MinimumWidth = 6;
            UsuarioId.Name = "UsuarioId";
            UsuarioId.ReadOnly = true;
            UsuarioId.Visible = false;
            // 
            // Column5
            // 
            Column5.HeaderText = "Estado";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // lblResultadosBusqueda
            // 
            lblResultadosBusqueda.AutoSize = true;
            lblResultadosBusqueda.Location = new Point(12, 81);
            lblResultadosBusqueda.Name = "lblResultadosBusqueda";
            lblResultadosBusqueda.Size = new Size(190, 20);
            lblResultadosBusqueda.TabIndex = 4;
            lblResultadosBusqueda.Text = "Resultados de la búsqueda:";
            // 
            // grbFicha
            // 
            grbFicha.BackColor = Color.PowderBlue;
            grbFicha.Controls.Add(lblPlanCompletar);
            grbFicha.Controls.Add(lblEmpresaCompletar);
            grbFicha.Controls.Add(lblEmailCompletar);
            grbFicha.Controls.Add(lblTelefonoCompletar);
            grbFicha.Controls.Add(lblTipoSangreCompletar);
            grbFicha.Controls.Add(lblFechaNacimientoCompletar);
            grbFicha.Controls.Add(lblDniCompletar);
            grbFicha.Controls.Add(lblNombreCompletar);
            grbFicha.Controls.Add(lblPlan);
            grbFicha.Controls.Add(lblEmail);
            grbFicha.Controls.Add(lblObraSocial);
            grbFicha.Controls.Add(lblNombre);
            grbFicha.Controls.Add(lblDni);
            grbFicha.Controls.Add(lblFechaNacimiento);
            grbFicha.Controls.Add(lblTipoSangre);
            grbFicha.Controls.Add(lblTelefono);
            grbFicha.Location = new Point(917, 12);
            grbFicha.Name = "grbFicha";
            grbFicha.Size = new Size(351, 280);
            grbFicha.TabIndex = 6;
            grbFicha.TabStop = false;
            grbFicha.Text = "Ficha del Paciente";
            // 
            // lblPlanCompletar
            // 
            lblPlanCompletar.AutoSize = true;
            lblPlanCompletar.Location = new Point(110, 248);
            lblPlanCompletar.Name = "lblPlanCompletar";
            lblPlanCompletar.Size = new Size(48, 20);
            lblPlanCompletar.TabIndex = 18;
            lblPlanCompletar.Text = "(plan)";
            // 
            // lblEmpresaCompletar
            // 
            lblEmpresaCompletar.AutoSize = true;
            lblEmpresaCompletar.Location = new Point(110, 216);
            lblEmpresaCompletar.Name = "lblEmpresaCompletar";
            lblEmpresaCompletar.Size = new Size(76, 20);
            lblEmpresaCompletar.TabIndex = 17;
            lblEmpresaCompletar.Text = "(empresa)";
            // 
            // lblEmailCompletar
            // 
            lblEmailCompletar.AutoSize = true;
            lblEmailCompletar.Location = new Point(110, 181);
            lblEmailCompletar.Name = "lblEmailCompletar";
            lblEmailCompletar.Size = new Size(56, 20);
            lblEmailCompletar.TabIndex = 16;
            lblEmailCompletar.Text = "(email)";
            // 
            // lblTelefonoCompletar
            // 
            lblTelefonoCompletar.AutoSize = true;
            lblTelefonoCompletar.Location = new Point(110, 152);
            lblTelefonoCompletar.Name = "lblTelefonoCompletar";
            lblTelefonoCompletar.Size = new Size(75, 20);
            lblTelefonoCompletar.TabIndex = 15;
            lblTelefonoCompletar.Text = "(telefono)";
            // 
            // lblTipoSangreCompletar
            // 
            lblTipoSangreCompletar.AutoSize = true;
            lblTipoSangreCompletar.Location = new Point(110, 118);
            lblTipoSangreCompletar.Name = "lblTipoSangreCompletar";
            lblTipoSangreCompletar.Size = new Size(46, 20);
            lblTipoSangreCompletar.TabIndex = 14;
            lblTipoSangreCompletar.Text = "(tipo)";
            // 
            // lblFechaNacimientoCompletar
            // 
            lblFechaNacimientoCompletar.AutoSize = true;
            lblFechaNacimientoCompletar.Location = new Point(110, 92);
            lblFechaNacimientoCompletar.Name = "lblFechaNacimientoCompletar";
            lblFechaNacimientoCompletar.Size = new Size(93, 20);
            lblFechaNacimientoCompletar.TabIndex = 13;
            lblFechaNacimientoCompletar.Text = "(nacimiento)";
            // 
            // lblDniCompletar
            // 
            lblDniCompletar.AutoSize = true;
            lblDniCompletar.Location = new Point(110, 60);
            lblDniCompletar.Name = "lblDniCompletar";
            lblDniCompletar.Size = new Size(40, 20);
            lblDniCompletar.TabIndex = 12;
            lblDniCompletar.Text = "(dni)";
            // 
            // lblNombreCompletar
            // 
            lblNombreCompletar.AutoSize = true;
            lblNombreCompletar.Location = new Point(108, 31);
            lblNombreCompletar.Name = "lblNombreCompletar";
            lblNombreCompletar.Size = new Size(71, 20);
            lblNombreCompletar.TabIndex = 11;
            lblNombreCompletar.Text = "(nombre)";
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(14, 248);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(40, 20);
            lblPlan.TabIndex = 10;
            lblPlan.Text = "Plan:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 181);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email:";
            // 
            // lblObraSocial
            // 
            lblObraSocial.AutoSize = true;
            lblObraSocial.Location = new Point(14, 216);
            lblObraSocial.Name = "lblObraSocial";
            lblObraSocial.Size = new Size(89, 20);
            lblObraSocial.TabIndex = 8;
            lblObraSocial.Text = "Obra Social:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(11, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Nombre:";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(11, 60);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 3;
            lblDni.Text = "DNI:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(11, 92);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(52, 20);
            lblFechaNacimiento.TabIndex = 2;
            lblFechaNacimiento.Text = "F. Nac:";
            // 
            // lblTipoSangre
            // 
            lblTipoSangre.AutoSize = true;
            lblTipoSangre.Location = new Point(11, 118);
            lblTipoSangre.Name = "lblTipoSangre";
            lblTipoSangre.Size = new Size(73, 20);
            lblTipoSangre.TabIndex = 1;
            lblTipoSangre.Text = "T. Sangre:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(14, 152);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(1163, 302);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(670, 39);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(385, 39);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 9;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(385, 9);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // FormConsultarPacientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1280, 343);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(btnLimpiar);
            Controls.Add(btnVolver);
            Controls.Add(grbFicha);
            Controls.Add(lblResultadosBusqueda);
            Controls.Add(dgvPacientes);
            Controls.Add(txtBusquedaRapida);
            Controls.Add(lblBusquedaRapida);
            Controls.Add(btnBuscar);
            MaximizeBox = false;
            Name = "FormConsultarPacientes";
            Text = "Consultar Pacientes";
            Load += FormConsultarPacientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            grbFicha.ResumeLayout(false);
            grbFicha.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscar;
        private Label lblBusquedaRapida;
        private TextBox txtBusquedaRapida;
        private DataGridView dgvPacientes;
        private Label lblResultadosBusqueda;
        private GroupBox grbFicha;
        private Label lblPlan;
        private Label lblEmail;
        private Label lblObraSocial;
        private Label lblNombre;
        private Label lblDni;
        private Label lblFechaNacimiento;
        private Label lblTipoSangre;
        private Label lblTelefono;
        private Label lblPlanCompletar;
        private Label lblEmpresaCompletar;
        private Label lblEmailCompletar;
        private Label lblTelefonoCompletar;
        private Label lblTipoSangreCompletar;
        private Label lblFechaNacimientoCompletar;
        private Label lblDniCompletar;
        private Label lblNombreCompletar;
        private Button btnVolver;
        private Button btnLimpiar;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn UsuarioId;
        private DataGridViewTextBoxColumn Column5;
        private ComboBox cmbEstado;
        private Label lblEstado;
    }
}