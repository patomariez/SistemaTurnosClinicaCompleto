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
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(17, 191);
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
            dtpHoraFin.Location = new Point(121, 116);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(149, 27);
            dtpHoraFin.TabIndex = 15;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(121, 74);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(151, 27);
            dtpHoraInicio.TabIndex = 16;
            dtpHoraInicio.Value = new DateTime(2026, 4, 24, 13, 59, 0, 0);
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(34, 116);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 17;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(17, 79);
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
            btnVolver.Location = new Point(178, 191);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(139, 37);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormGestionarHorarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(345, 252);
            Controls.Add(btnVolver);
            Controls.Add(lblDia);
            Controls.Add(lblHoraInicio);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpHoraFin);
            Controls.Add(cmbDia);
            Controls.Add(btnRegistrar);
            Name = "FormGestionarHorarios";
            Text = "Registrar Horarios";
            Load += FormGestionarHorarios_Load;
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
    }
}
