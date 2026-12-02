namespace SistemaGestionTurnosClinica
{
    partial class FormEliminarHorarioAtencion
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
            dgvHorariosAtencion = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            btnVolver = new Button();
            lblDia = new Label();
            lblHoraInicio = new Label();
            lblHoraFin = new Label();
            dtpHoraInicio = new DateTimePicker();
            dtpHoraFin = new DateTimePicker();
            cmbDia = new ComboBox();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHorariosAtencion).BeginInit();
            SuspendLayout();
            // 
            // dgvHorariosAtencion
            // 
            dgvHorariosAtencion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHorariosAtencion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorariosAtencion.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvHorariosAtencion.Location = new Point(12, 12);
            dgvHorariosAtencion.Name = "dgvHorariosAtencion";
            dgvHorariosAtencion.RowHeadersWidth = 51;
            dgvHorariosAtencion.Size = new Size(776, 188);
            dgvHorariosAtencion.TabIndex = 38;
            dgvHorariosAtencion.CellClick += dgvHorariosAtencion_CellClick;
            dgvHorariosAtencion.CellFormatting += dgvHorariosAtencion_CellFormatting;
            // 
            // Column1
            // 
            Column1.HeaderText = "Día";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Hora Inicio";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Hora Fin";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(404, 299);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(139, 37);
            btnVolver.TabIndex = 37;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(31, 225);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(35, 20);
            lblDia.TabIndex = 36;
            lblDia.Text = "Día:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(262, 230);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(85, 20);
            lblHoraInicio.TabIndex = 35;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(535, 230);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 34;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(366, 225);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(151, 27);
            dtpHoraInicio.TabIndex = 33;
            dtpHoraInicio.Value = new DateTime(2026, 4, 24, 13, 59, 0, 0);
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(624, 223);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(149, 27);
            dtpHoraFin.TabIndex = 32;
            // 
            // cmbDia
            // 
            cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDia.FormattingEnabled = true;
            cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia.Location = new Point(85, 222);
            cmbDia.Name = "cmbDia";
            cmbDia.Size = new Size(151, 28);
            cmbDia.TabIndex = 31;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(228, 299);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(139, 37);
            btnEliminar.TabIndex = 30;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FormEliminarHorarioAtencion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(800, 347);
            Controls.Add(dgvHorariosAtencion);
            Controls.Add(btnVolver);
            Controls.Add(lblDia);
            Controls.Add(lblHoraInicio);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpHoraFin);
            Controls.Add(cmbDia);
            Controls.Add(btnEliminar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarHorarioAtencion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Horario de Atencion";
            Load += FormEliminarHorarioAtencion_Load;
            Shown += FormEliminarHorarioAtencion_Shown;
            ((System.ComponentModel.ISupportInitialize)dgvHorariosAtencion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvHorariosAtencion;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button btnVolver;
        private Label lblDia;
        private Label lblHoraInicio;
        private Label lblHoraFin;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpHoraFin;
        private ComboBox cmbDia;
        private Button btnEliminar;
    }
}