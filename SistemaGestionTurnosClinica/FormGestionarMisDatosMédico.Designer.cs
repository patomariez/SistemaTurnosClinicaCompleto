namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarMisDatosMédico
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
            clbEspecialidades = new CheckedListBox();
            txtMatricula = new TextBox();
            lblMatricula = new Label();
            lblEspecialidades = new Label();
            btnGuardar = new Button();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // clbEspecialidades
            // 
            clbEspecialidades.FormattingEnabled = true;
            clbEspecialidades.Items.AddRange(new object[] { "Cardiología", "Traumatología", "Cirugía" });
            clbEspecialidades.Location = new Point(483, 22);
            clbEspecialidades.Name = "clbEspecialidades";
            clbEspecialidades.Size = new Size(150, 114);
            clbEspecialidades.TabIndex = 101;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(103, 22);
            txtMatricula.MaxLength = 9;
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(151, 27);
            txtMatricula.TabIndex = 100;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(23, 25);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 99;
            lblMatricula.Text = "Matrícula:";
            // 
            // lblEspecialidades
            // 
            lblEspecialidades.AutoSize = true;
            lblEspecialidades.Location = new Point(344, 25);
            lblEspecialidades.Name = "lblEspecialidades";
            lblEspecialidades.Size = new Size(116, 20);
            lblEspecialidades.TabIndex = 98;
            lblEspecialidades.Text = "Especialidad/es:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(94, 154);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 44);
            btnGuardar.TabIndex = 97;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(268, 154);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(132, 44);
            btnVolver.TabIndex = 96;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormGestionarMisDatosMédico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(652, 218);
            Controls.Add(clbEspecialidades);
            Controls.Add(txtMatricula);
            Controls.Add(lblMatricula);
            Controls.Add(lblEspecialidades);
            Controls.Add(btnGuardar);
            Controls.Add(btnVolver);
            MaximizeBox = false;
            Name = "FormGestionarMisDatosMédico";
            Text = "Gestionar Mis Datos de Médico";
            Load += FormGestionarMisDatosMédico_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox clbEspecialidades;
        private TextBox txtMatricula;
        private Label lblMatricula;
        private Label lblEspecialidades;
        private Button btnGuardar;
        private Button btnVolver;
    }
}