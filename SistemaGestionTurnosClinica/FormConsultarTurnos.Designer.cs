namespace SistemaGestionTurnosClinica
{
    partial class FormConsultarTurnos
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
            dgvTurnos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            dtpFecha = new DateTimePicker();
            btnBuscar = new Button();
            lblMedico = new Label();
            lblPaciente = new Label();
            lblFecha = new Label();
            cmbMedico = new ComboBox();
            cmbPaciente = new ComboBox();
            cbFecha = new CheckBox();
            lblEspecialidad = new Label();
            cmbEspecialidad = new ComboBox();
            btnVolver = new Button();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            lblPaginacion = new Label();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // dgvTurnos
            // 
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dgvTurnos.Location = new Point(12, 249);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.Size = new Size(897, 310);
            dgvTurnos.TabIndex = 0;
            dgvTurnos.CellFormatting += dgvTurnos_CellFormatting;
            dgvTurnos.ColumnHeaderMouseDoubleClick += dgvTurnos_ColumnHeaderMouseDoubleClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Fecha";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Hora";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Médico";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Paciente";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column5.HeaderText = "Especialidad";
            Column5.MinimumWidth = 155;
            Column5.Name = "Column5";
            Column5.Width = 155;
            // 
            // Column6
            // 
            Column6.HeaderText = "Estado";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(167, 143);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(281, 27);
            dtpFecha.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(293, 198);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(454, 29);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 3;
            lblMedico.Text = "Médico:";
            // 
            // lblPaciente
            // 
            lblPaciente.AutoSize = true;
            lblPaciente.Location = new Point(76, 84);
            lblPaciente.Name = "lblPaciente";
            lblPaciente.Size = new Size(67, 20);
            lblPaciente.TabIndex = 4;
            lblPaciente.Text = "Paciente:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(86, 143);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Fecha:";
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(538, 26);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(151, 28);
            cmbMedico.TabIndex = 6;
            // 
            // cmbPaciente
            // 
            cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaciente.FormattingEnabled = true;
            cmbPaciente.Location = new Point(167, 84);
            cmbPaciente.Name = "cmbPaciente";
            cmbPaciente.Size = new Size(151, 28);
            cmbPaciente.TabIndex = 7;
            // 
            // cbFecha
            // 
            cbFecha.AutoSize = true;
            cbFecha.Location = new Point(63, 143);
            cbFecha.Name = "cbFecha";
            cbFecha.Size = new Size(18, 17);
            cbFecha.TabIndex = 8;
            cbFecha.UseVisualStyleBackColor = true;
            cbFecha.CheckedChanged += cbFecha_CheckedChanged;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(47, 26);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 9;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(167, 23);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(151, 28);
            cmbEspecialidad.TabIndex = 10;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(623, 198);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(538, 79);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 12;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(459, 79);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 13;
            lblEstado.Text = "Estado:";
            // 
            // lblPaginacion
            // 
            lblPaginacion.AutoSize = true;
            lblPaginacion.Location = new Point(413, 569);
            lblPaginacion.Name = "lblPaginacion";
            lblPaginacion.Size = new Size(87, 20);
            lblPaginacion.TabIndex = 82;
            lblPaginacion.Text = "Página 1 / 1";
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(100, 565);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(139, 29);
            btnAnterior.TabIndex = 81;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(706, 565);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(139, 29);
            btnSiguiente.TabIndex = 80;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(422, 198);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 83;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FormConsultarTurnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(921, 622);
            Controls.Add(btnLimpiar);
            Controls.Add(lblPaginacion);
            Controls.Add(btnAnterior);
            Controls.Add(btnSiguiente);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(btnVolver);
            Controls.Add(cmbEspecialidad);
            Controls.Add(lblEspecialidad);
            Controls.Add(cbFecha);
            Controls.Add(cmbPaciente);
            Controls.Add(cmbMedico);
            Controls.Add(lblFecha);
            Controls.Add(lblPaciente);
            Controls.Add(lblMedico);
            Controls.Add(btnBuscar);
            Controls.Add(dtpFecha);
            Controls.Add(dgvTurnos);
            MaximizeBox = false;
            Name = "FormConsultarTurnos";
            Text = "Consultar Turnos";
            Load += FormConsultarTurnos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTurnos;
        private DateTimePicker dtpFecha;
        private Button btnBuscar;
        private Label lblMedico;
        private Label lblPaciente;
        private Label lblFecha;
        private ComboBox cmbMedico;
        private ComboBox cmbPaciente;
        private CheckBox cbFecha;
        private Label lblEspecialidad;
        private ComboBox cmbEspecialidad;
        private Button btnVolver;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Label lblPaginacion;
        private Button btnAnterior;
        private Button btnSiguiente;
        private Button btnLimpiar;
    }
}