namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarHorarios
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRegistrar = new Button();
            cmbDia = new ComboBox();
            dtpHoraFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            lblHoraFin = new Label();
            lblHoraInicio = new Label();
            lblDia = new Label();
            btnVolver = new Button();
            lblDuracion = new Label();
            numDuracionTurno = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).BeginInit();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(17, 211);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(139, 37);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbDia
            // 
            cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDia.FormattingEnabled = true;
            cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia.Location = new Point(121, 24);
            cmbDia.Name = "cmbDia";
            cmbDia.Size = new Size(151, 28);
            cmbDia.TabIndex = 13;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.Location = new Point(121, 109);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(149, 27);
            dtpHoraFin.TabIndex = 15;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(121, 67);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(151, 27);
            dtpHoraInicio.TabIndex = 16;
            dtpHoraInicio.Value = new DateTime(2026, 4, 24, 13, 59, 0, 0);
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(34, 109);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 17;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(17, 72);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(85, 20);
            lblHoraInicio.TabIndex = 18;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(67, 27);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(35, 20);
            lblDia.TabIndex = 19;
            lblDia.Text = "Día:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(178, 211);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(139, 37);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(12, 157);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(177, 20);
            lblDuracion.TabIndex = 21;
            lblDuracion.Text = "Duración de turnos (min):";
            // 
            // numDuracionTurno
            // 
            numDuracionTurno.Location = new Point(195, 155);
            numDuracionTurno.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            numDuracionTurno.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuracionTurno.Name = "numDuracionTurno";
            numDuracionTurno.Size = new Size(52, 27);
            numDuracionTurno.TabIndex = 22;
            numDuracionTurno.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // FormGestionarHorarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(345, 260);
            Controls.Add(numDuracionTurno);
            Controls.Add(lblDuracion);
            Controls.Add(btnVolver);
            Controls.Add(lblDia);
            Controls.Add(lblHoraInicio);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpHoraFin);
            Controls.Add(cmbDia);
            Controls.Add(btnRegistrar);
            Name = "FormGestionarHorarios";
            Tag = "Form Registrar Horarios";
            Text = "Registrar Horarios";
            Load += FormGestionarHorarios_Load;
            ((System.ComponentModel.ISupportInitialize)numDuracionTurno).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private ComboBox cmbDia;
        private DateTimePicker dtpHoraFin;
        private DateTimePicker dtpHoraInicio;
        private Label lblHoraFin;
        private Label lblHoraInicio;
        private Label lblDia;
        private Button btnVolver;
        private Label lblDuracion;
        private NumericUpDown numDuracionTurno;
    }
}
