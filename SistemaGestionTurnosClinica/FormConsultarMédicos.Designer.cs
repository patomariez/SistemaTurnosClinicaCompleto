namespace SistemaGestionTurnosClinica
{
    partial class FormConsultarMédicos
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
            grbFicha = new GroupBox();
            lstEspecialidades = new ListBox();
            lblEmailCompletar = new Label();
            lblTelefonoCompletar = new Label();
            lblMatriculaCompletar = new Label();
            lblNombreCompletar = new Label();
            lblEmail = new Label();
            lblNombre = new Label();
            lblMatricula = new Label();
            lblEspecialidades = new Label();
            lblTelefono = new Label();
            lblResultados = new Label();
            dgvMedicos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            PersonaId = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            txtBusqueda = new TextBox();
            lblBusquedaRapida = new Label();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            grbFicha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(1151, 310);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 14;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // grbFicha
            // 
            grbFicha.BackColor = Color.PowderBlue;
            grbFicha.Controls.Add(lstEspecialidades);
            grbFicha.Controls.Add(lblEmailCompletar);
            grbFicha.Controls.Add(lblTelefonoCompletar);
            grbFicha.Controls.Add(lblMatriculaCompletar);
            grbFicha.Controls.Add(lblNombreCompletar);
            grbFicha.Controls.Add(lblEmail);
            grbFicha.Controls.Add(lblNombre);
            grbFicha.Controls.Add(lblMatricula);
            grbFicha.Controls.Add(lblEspecialidades);
            grbFicha.Controls.Add(lblTelefono);
            grbFicha.Location = new Point(921, 24);
            grbFicha.Name = "grbFicha";
            grbFicha.Size = new Size(351, 280);
            grbFicha.TabIndex = 13;
            grbFicha.TabStop = false;
            grbFicha.Text = "Ficha del Médico";
            // 
            // lstEspecialidades
            // 
            lstEspecialidades.BackColor = Color.PowderBlue;
            lstEspecialidades.ForeColor = SystemColors.ControlText;
            lstEspecialidades.FormattingEnabled = true;
            lstEspecialidades.Location = new Point(136, 164);
            lstEspecialidades.Name = "lstEspecialidades";
            lstEspecialidades.Size = new Size(150, 104);
            lstEspecialidades.TabIndex = 19;
            // 
            // lblEmailCompletar
            // 
            lblEmailCompletar.AutoSize = true;
            lblEmailCompletar.Location = new Point(110, 121);
            lblEmailCompletar.Name = "lblEmailCompletar";
            lblEmailCompletar.Size = new Size(56, 20);
            lblEmailCompletar.TabIndex = 16;
            lblEmailCompletar.Text = "(email)";
            // 
            // lblTelefonoCompletar
            // 
            lblTelefonoCompletar.AutoSize = true;
            lblTelefonoCompletar.Location = new Point(110, 92);
            lblTelefonoCompletar.Name = "lblTelefonoCompletar";
            lblTelefonoCompletar.Size = new Size(75, 20);
            lblTelefonoCompletar.TabIndex = 15;
            lblTelefonoCompletar.Text = "(telefono)";
            // 
            // lblMatriculaCompletar
            // 
            lblMatriculaCompletar.AutoSize = true;
            lblMatriculaCompletar.Location = new Point(108, 60);
            lblMatriculaCompletar.Name = "lblMatriculaCompletar";
            lblMatriculaCompletar.Size = new Size(81, 20);
            lblMatriculaCompletar.TabIndex = 12;
            lblMatriculaCompletar.Text = "(matrícula)";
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
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 121);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email:";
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
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(11, 60);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 3;
            lblMatricula.Text = "Matrícula:";
            // 
            // lblEspecialidades
            // 
            lblEspecialidades.AutoSize = true;
            lblEspecialidades.Location = new Point(14, 164);
            lblEspecialidades.Name = "lblEspecialidades";
            lblEspecialidades.Size = new Size(116, 20);
            lblEspecialidades.TabIndex = 2;
            lblEspecialidades.Text = "Especialidad/es:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(14, 92);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblResultados
            // 
            lblResultados.AutoSize = true;
            lblResultados.Location = new Point(12, 93);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(190, 20);
            lblResultados.TabIndex = 12;
            lblResultados.Text = "Resultados de la búsqueda:";
            // 
            // dgvMedicos
            // 
            dgvMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, PersonaId, Column5 });
            dgvMedicos.Location = new Point(12, 116);
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.ReadOnly = true;
            dgvMedicos.RowHeadersWidth = 51;
            dgvMedicos.Size = new Size(878, 188);
            dgvMedicos.TabIndex = 11;
            dgvMedicos.CellClick += dgvMedicos_CellClick;
            dgvMedicos.CellFormatting += dgvMedicos_CellFormatting;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Matricula";
            Column1.HeaderText = "Matrícula";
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
            // PersonaId
            // 
            PersonaId.DataPropertyName = "PersonaId";
            PersonaId.HeaderText = "PersonaId";
            PersonaId.MinimumWidth = 6;
            PersonaId.Name = "PersonaId";
            PersonaId.ReadOnly = true;
            PersonaId.Visible = false;
            // 
            // Column5
            // 
            Column5.HeaderText = "Estado";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Location = new Point(81, 52);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(265, 27);
            txtBusqueda.TabIndex = 10;
            // 
            // lblBusquedaRapida
            // 
            lblBusquedaRapida.AutoSize = true;
            lblBusquedaRapida.Location = new Point(28, 21);
            lblBusquedaRapida.Name = "lblBusquedaRapida";
            lblBusquedaRapida.Size = new Size(124, 20);
            lblBusquedaRapida.TabIndex = 9;
            lblBusquedaRapida.Text = "Búsqueda rápida:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(583, 50);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(683, 51);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 28);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(386, 22);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 17;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(386, 52);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 16;
            // 
            // FormConsultarMédicos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1284, 350);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(btnLimpiar);
            Controls.Add(btnVolver);
            Controls.Add(grbFicha);
            Controls.Add(lblResultados);
            Controls.Add(dgvMedicos);
            Controls.Add(txtBusqueda);
            Controls.Add(lblBusquedaRapida);
            Controls.Add(btnBuscar);
            MaximizeBox = false;
            Name = "FormConsultarMédicos";
            Text = "Consultar Médicos";
            Load += FormConsultarMédicos_Load;
            grbFicha.ResumeLayout(false);
            grbFicha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private GroupBox grbFicha;
        private Label lblEmailCompletar;
        private Label lblTelefonoCompletar;
        private Label lblMatriculaCompletar;
        private Label lblNombreCompletar;
        private Label lblEmail;
        private Label lblNombre;
        private Label lblMatricula;
        private Label lblEspecialidades;
        private Label lblTelefono;
        private Label lblResultados;
        private DataGridView dgvMedicos;
        private TextBox txtBusqueda;
        private Label lblBusquedaRapida;
        private Button btnBuscar;
        private ListBox lstEspecialidades;
        private Button btnLimpiar;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn PersonaId;
        private DataGridViewTextBoxColumn Column5;
        private Label lblEstado;
        private ComboBox cmbEstado;
    }
}