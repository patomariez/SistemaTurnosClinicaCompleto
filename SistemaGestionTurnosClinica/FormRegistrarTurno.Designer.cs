namespace SistemaGestionTurnosClinica
{
    partial class FormRegistrarTurno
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
            cmbEspecialidad = new ComboBox();
            cmbMedico = new ComboBox();
            dtpFecha = new DateTimePicker();
            lblEspecialidad = new Label();
            lblMedico = new Label();
            lblFecha = new Label();
            dgvHoras = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Especialidad = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            btnConfirmarTurno = new Button();
            btnVolver = new Button();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            SuspendLayout();
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(170, 32);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(151, 28);
            cmbEspecialidad.TabIndex = 0;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(170, 75);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(151, 28);
            cmbMedico.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(170, 118);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(288, 27);
            dtpFecha.TabIndex = 2;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(42, 32);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 3;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(76, 78);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 4;
            lblMedico.Text = "Médico:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(88, 123);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Fecha:";
            // 
            // dgvHoras
            // 
            dgvHoras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { Column2, Especialidad, Column1 });
            dgvHoras.Location = new Point(534, 22);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.Size = new Size(625, 186);
            dgvHoras.TabIndex = 6;
            dgvHoras.CellClick += dgvHoras_CellClick;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "MedicoNombre";
            Column2.HeaderText = "Médico";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Especialidad
            // 
            Especialidad.DataPropertyName = "Especialidad";
            Especialidad.HeaderText = "Especialidad";
            Especialidad.MinimumWidth = 6;
            Especialidad.Name = "Especialidad";
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Hora";
            Column1.HeaderText = "Hora";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Location = new Point(170, 232);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(138, 39);
            btnConfirmarTurno.TabIndex = 7;
            btnConfirmarTurno.Text = "Confirmar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(362, 232);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(138, 39);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(288, 165);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // FormRegistrarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1171, 290);
            Controls.Add(btnBuscar);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(dgvHoras);
            Controls.Add(lblFecha);
            Controls.Add(lblMedico);
            Controls.Add(lblEspecialidad);
            Controls.Add(dtpFecha);
            Controls.Add(cmbMedico);
            Controls.Add(cmbEspecialidad);
            Name = "FormRegistrarTurno";
            Text = "Registrar Turno";
            Load += FormRegistrarTurno_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEspecialidad;
        private ComboBox cmbMedico;
        private DateTimePicker dtpFecha;
        private Label lblEspecialidad;
        private Label lblMedico;
        private Label lblFecha;
        private DataGridView dgvHoras;
        private Button btnConfirmarTurno;
        private Button btnVolver;
        private Button btnBuscar;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Especialidad;
        private DataGridViewTextBoxColumn Column1;
    }
}