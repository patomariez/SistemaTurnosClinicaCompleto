namespace SistemaGestionTurnosClinica
{
    partial class FormGestionarMisDatosPaciente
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
            lblOpcional = new Label();
            lblHistorial = new Label();
            txtHistorial = new TextBox();
            grbObraSocial = new GroupBox();
            cmbPlan = new ComboBox();
            lblPlan = new Label();
            cmbEmpresa = new ComboBox();
            lblEmpresa = new Label();
            cmbTipoSanguineo = new ComboBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtDni = new TextBox();
            txtDireccion = new TextBox();
            lblDni = new Label();
            lblFechaNacimiento = new Label();
            lblDireccion = new Label();
            lblTipoSanguineo = new Label();
            btnGuardar = new Button();
            btnVolver = new Button();
            grbObraSocial.SuspendLayout();
            SuspendLayout();
            // 
            // lblOpcional
            // 
            lblOpcional.AutoSize = true;
            lblOpcional.Location = new Point(345, 285);
            lblOpcional.Name = "lblOpcional";
            lblOpcional.Size = new Size(79, 20);
            lblOpcional.TabIndex = 102;
            lblOpcional.Text = "(Opcional)";
            // 
            // lblHistorial
            // 
            lblHistorial.AutoSize = true;
            lblHistorial.Location = new Point(100, 255);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(122, 20);
            lblHistorial.TabIndex = 101;
            lblHistorial.Text = "Historial Médico:";
            // 
            // txtHistorial
            // 
            txtHistorial.Location = new Point(251, 255);
            txtHistorial.Name = "txtHistorial";
            txtHistorial.Size = new Size(268, 27);
            txtHistorial.TabIndex = 100;
            // 
            // grbObraSocial
            // 
            grbObraSocial.Controls.Add(cmbPlan);
            grbObraSocial.Controls.Add(lblPlan);
            grbObraSocial.Controls.Add(cmbEmpresa);
            grbObraSocial.Controls.Add(lblEmpresa);
            grbObraSocial.Location = new Point(544, 25);
            grbObraSocial.Name = "grbObraSocial";
            grbObraSocial.Size = new Size(286, 257);
            grbObraSocial.TabIndex = 99;
            grbObraSocial.TabStop = false;
            grbObraSocial.Text = "Obra Social";
            // 
            // cmbPlan
            // 
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(123, 123);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(151, 28);
            cmbPlan.TabIndex = 16;
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(57, 123);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(40, 20);
            lblPlan.TabIndex = 15;
            lblPlan.Text = "Plan:";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(123, 68);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 11;
            cmbEmpresa.SelectedIndexChanged += cmbEmpresa_SelectedIndexChanged;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(28, 71);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 14;
            lblEmpresa.Text = "Empresa:";
            // 
            // cmbTipoSanguineo
            // 
            cmbTipoSanguineo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoSanguineo.FormattingEnabled = true;
            cmbTipoSanguineo.Location = new Point(251, 200);
            cmbTipoSanguineo.Name = "cmbTipoSanguineo";
            cmbTipoSanguineo.Size = new Size(64, 28);
            cmbTipoSanguineo.TabIndex = 98;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(251, 108);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(268, 27);
            dtpFechaNacimiento.TabIndex = 97;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(251, 62);
            txtDni.MaxLength = 8;
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(151, 27);
            txtDni.TabIndex = 96;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(251, 149);
            txtDireccion.MaxLength = 100;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(201, 27);
            txtDireccion.TabIndex = 95;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(184, 69);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 94;
            lblDni.Text = "DNI:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(70, 108);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(152, 20);
            lblFechaNacimiento.TabIndex = 93;
            lblFechaNacimiento.Text = "Fecha de Nacimiento:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(147, 152);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 92;
            lblDireccion.Text = "Dirección:";
            // 
            // lblTipoSanguineo
            // 
            lblTipoSanguineo.AutoSize = true;
            lblTipoSanguineo.Location = new Point(106, 200);
            lblTipoSanguineo.Name = "lblTipoSanguineo";
            lblTipoSanguineo.Size = new Size(116, 20);
            lblTipoSanguineo.TabIndex = 91;
            lblTipoSanguineo.Text = "Tipo Sanguíneo:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(292, 335);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(132, 44);
            btnGuardar.TabIndex = 90;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(480, 335);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(132, 44);
            btnVolver.TabIndex = 89;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormGestionarMisDatosPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(857, 396);
            Controls.Add(lblOpcional);
            Controls.Add(lblHistorial);
            Controls.Add(txtHistorial);
            Controls.Add(grbObraSocial);
            Controls.Add(cmbTipoSanguineo);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtDni);
            Controls.Add(txtDireccion);
            Controls.Add(lblDni);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(lblDireccion);
            Controls.Add(lblTipoSanguineo);
            Controls.Add(btnGuardar);
            Controls.Add(btnVolver);
            MaximizeBox = false;
            Name = "FormGestionarMisDatosPaciente";
            Text = "Modificar Mis Datos Paciente";
            Load += FormModificarMisDatosPaciente_Load;
            grbObraSocial.ResumeLayout(false);
            grbObraSocial.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOpcional;
        private Label lblHistorial;
        private TextBox txtHistorial;
        private GroupBox grbObraSocial;
        private Label lblPlan;
        private ComboBox cmbEmpresa;
        private Label lblEmpresa;
        private ComboBox cmbTipoSanguineo;
        private DateTimePicker dtpFechaNacimiento;
        private TextBox txtDni;
        private TextBox txtDireccion;
        private Label lblDni;
        private Label lblFechaNacimiento;
        private Label lblDireccion;
        private Label lblTipoSanguineo;
        private Button btnGuardar;
        private Button btnVolver;
        private ComboBox cmbPlan;
    }
}