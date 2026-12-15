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
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvHoras = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            btnBuscarHorarios = new Button();
            button1 = new Button();
            button2 = new Button();
            lblFecha = new Label();
            cmbEspecialidad = new ComboBox();
            lblMedico = new Label();
            cmbMedico = new ComboBox();
            lblEspecialidad = new Label();
            dtpFecha = new DateTimePicker();
            btnVolver = new Button();
            btnConfirmarTurno = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.27558F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.72442F));
            tableLayoutPanel1.Controls.Add(dgvHoras, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(987, 260);
            tableLayoutPanel1.TabIndex = 127;
            // 
            // dgvHoras
            // 
            dgvHoras.AllowUserToAddRows = false;
            dgvHoras.AllowUserToDeleteRows = false;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dgvHoras.Dock = DockStyle.Fill;
            dgvHoras.Location = new Point(440, 3);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.ReadOnly = true;
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoras.Size = new Size(544, 254);
            dgvHoras.TabIndex = 15;
            dgvHoras.CellClick += dgvHoras_CellClick_1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "MedicoNombre";
            dataGridViewTextBoxColumn1.HeaderText = "Médico";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Hora";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Especialidad";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSteelBlue;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnBuscarHorarios);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(lblFecha);
            panel2.Controls.Add(cmbEspecialidad);
            panel2.Controls.Add(lblMedico);
            panel2.Controls.Add(cmbMedico);
            panel2.Controls.Add(lblEspecialidad);
            panel2.Controls.Add(dtpFecha);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(431, 254);
            panel2.TabIndex = 126;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(406, 335);
            label1.Name = "label1";
            label1.Size = new Size(244, 20);
            label1.TabIndex = 127;
            label1.Text = "(usuario del paciente seleccionado)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 335);
            label2.Name = "label2";
            label2.Size = new Size(160, 20);
            label2.TabIndex = 126;
            label2.Text = "Paciente Seleccionado:";
            // 
            // btnBuscarHorarios
            // 
            btnBuscarHorarios.Location = new Point(151, 186);
            btnBuscarHorarios.Name = "btnBuscarHorarios";
            btnBuscarHorarios.Size = new Size(143, 29);
            btnBuscarHorarios.TabIndex = 124;
            btnBuscarHorarios.Text = "Buscar Horarios";
            btnBuscarHorarios.UseVisualStyleBackColor = true;
            btnBuscarHorarios.Click += btnBuscarHorarios_Click;
            // 
            // button1
            // 
            button1.Location = new Point(676, 85);
            button1.Name = "button1";
            button1.Size = new Size(125, 47);
            button1.TabIndex = 123;
            button1.Text = "Todos";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(676, 15);
            button2.Name = "button2";
            button2.Size = new Size(126, 45);
            button2.TabIndex = 122;
            button2.Text = "Filtrar";
            button2.UseVisualStyleBackColor = true;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(116, 123);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 14;
            lblFecha.Text = "Fecha:";
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(171, 24);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(183, 28);
            cmbEspecialidad.TabIndex = 9;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged_1;
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(104, 73);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 13;
            lblMedico.Text = "Médico:";
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(171, 70);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(183, 28);
            cmbMedico.TabIndex = 10;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(69, 27);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 12;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(171, 118);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(125, 27);
            dtpFecha.TabIndex = 11;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVolver.Location = new Point(570, 295);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(87, 27);
            btnVolver.TabIndex = 129;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click_1;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnConfirmarTurno.Location = new Point(317, 287);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(156, 43);
            btnConfirmarTurno.TabIndex = 128;
            btnConfirmarTurno.Text = "Reservar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click_1;
            // 
            // FormRegistrarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1003, 334);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(tableLayoutPanel1);
            MaximizeBox = false;
            Name = "FormRegistrarTurno";
            Text = "Registrar Turno";
            Load += FormRegistrarTurno_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dgvHoras;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Button btnBuscarHorarios;
        private Button button1;
        private Button button2;
        private Label lblFecha;
        private ComboBox cmbEspecialidad;
        private Label lblMedico;
        private ComboBox cmbMedico;
        private Label lblEspecialidad;
        private DateTimePicker dtpFecha;
        private Button btnVolver;
        private Button btnConfirmarTurno;
    }
}