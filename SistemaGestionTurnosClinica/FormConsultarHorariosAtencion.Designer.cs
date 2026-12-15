namespace SistemaGestionTurnosClinica
{
    partial class FormConsultarHorariosAtencion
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
            dgvHorarios = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            lblMedico = new Label();
            btnBuscar = new Button();
            cmbDia = new ComboBox();
            cmbMedico = new ComboBox();
            dtpHoraFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            lblA = new Label();
            lblRangoHorario = new Label();
            lblDia = new Label();
            cbFiltrarHora = new CheckBox();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(95, 318);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 14;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dgvHorarios
            // 
            dgvHorarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHorarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorarios.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvHorarios.Location = new Point(12, 113);
            dgvHorarios.Name = "dgvHorarios";
            dgvHorarios.ReadOnly = true;
            dgvHorarios.RowHeadersWidth = 51;
            dgvHorarios.Size = new Size(676, 188);
            dgvHorarios.TabIndex = 11;
            dgvHorarios.CellFormatting += dgvHorarios_CellFormatting;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Medico";
            Column1.HeaderText = "Médico";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Dia";
            Column2.HeaderText = "Día";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "HoraInicio";
            Column3.HeaderText = "Hora Inicio";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "HoraFin";
            Column4.HeaderText = "Hora Fin";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(27, 18);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 9;
            lblMedico.Text = "Médico:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(428, 78);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // cmbDia
            // 
            cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDia.FormattingEnabled = true;
            cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia.Location = new Point(95, 63);
            cmbDia.Name = "cmbDia";
            cmbDia.Size = new Size(151, 28);
            cmbDia.TabIndex = 15;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(95, 12);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(151, 28);
            cmbMedico.TabIndex = 16;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(576, 36);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(99, 27);
            dtpHoraFin.TabIndex = 17;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(428, 36);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(99, 27);
            dtpHoraInicio.TabIndex = 18;
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new Point(542, 41);
            lblA.Name = "lblA";
            lblA.Size = new Size(17, 20);
            lblA.TabIndex = 19;
            lblA.Text = "a";
            // 
            // lblRangoHorario
            // 
            lblRangoHorario.AutoSize = true;
            lblRangoHorario.Location = new Point(312, 36);
            lblRangoHorario.Name = "lblRangoHorario";
            lblRangoHorario.Size = new Size(110, 20);
            lblRangoHorario.TabIndex = 20;
            lblRangoHorario.Text = "Rango Horario:";
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(54, 63);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(35, 20);
            lblDia.TabIndex = 21;
            lblDia.Text = "Día:";
            // 
            // cbFiltrarHora
            // 
            cbFiltrarHora.AutoSize = true;
            cbFiltrarHora.Location = new Point(312, 6);
            cbFiltrarHora.Name = "cbFiltrarHora";
            cbFiltrarHora.Size = new Size(133, 24);
            cbFiltrarHora.TabIndex = 22;
            cbFiltrarHora.Text = "Filtrar por Hora";
            cbFiltrarHora.UseVisualStyleBackColor = true;
            cbFiltrarHora.CheckedChanged += cbFiltrarHora_CheckedChanged;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(542, 78);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 23;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FormConsultarHorariosAtencion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(708, 359);
            Controls.Add(btnLimpiar);
            Controls.Add(cbFiltrarHora);
            Controls.Add(lblDia);
            Controls.Add(lblRangoHorario);
            Controls.Add(lblA);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpHoraFin);
            Controls.Add(cmbMedico);
            Controls.Add(cmbDia);
            Controls.Add(btnVolver);
            Controls.Add(dgvHorarios);
            Controls.Add(lblMedico);
            Controls.Add(btnBuscar);
            MaximizeBox = false;
            Name = "FormConsultarHorariosAtencion";
            Text = "Consultar Horarios de Atencion";
            Load += FormConsultarHorariosAtencion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private DataGridView dgvHorarios;
        private Label lblMedico;
        private Button btnBuscar;
        private ComboBox cmbDia;
        private ComboBox cmbMedico;
        private DateTimePicker dtpHoraFin;
        private DateTimePicker dtpHoraInicio;
        private Label lblA;
        private Label lblRangoHorario;
        private Label lblDia;
        private CheckBox cbFiltrarHora;
        private Button btnLimpiar;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}