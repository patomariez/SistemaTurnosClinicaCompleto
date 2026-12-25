namespace Vista
{
    partial class FormAltaRapidaPaciente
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
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            txtMail = new TextBox();
            txtApellido = new TextBox();
            txtDni = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            cmbEmpresa = new ComboBox();
            cmbPlan = new ComboBox();
            btnVolver = new Button();
            btnGuardar = new Button();
            lblMail = new Label();
            lblTelefono = new Label();
            lblNombre = new Label();
            lblPlan = new Label();
            lblEmpresa = new Label();
            lblFechaNacimiento = new Label();
            lblApellido = new Label();
            lblDni = new Label();
            grbOpcionales = new GroupBox();
            lblObraSocial = new Label();
            grbObligatorio = new GroupBox();
            grbOpcionales.SuspendLayout();
            grbObligatorio.SuspendLayout();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(347, 36);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 0;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(130, 44);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(158, 27);
            txtTelefono.TabIndex = 1;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(130, 90);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(158, 27);
            txtMail.TabIndex = 2;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(603, 39);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 3;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(63, 36);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(157, 27);
            txtDni.TabIndex = 4;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(177, 157);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(146, 27);
            dtpFechaNacimiento.TabIndex = 5;
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(528, 68);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(200, 28);
            cmbEmpresa.TabIndex = 6;
            cmbEmpresa.SelectedIndexChanged += cmbEmpresa_SelectedIndexChanged;
            // 
            // cmbPlan
            // 
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(528, 122);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(200, 28);
            cmbPlan.TabIndex = 7;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(529, 361);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(122, 30);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(178, 361);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(122, 30);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(83, 90);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 10;
            lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(54, 47);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 11;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(274, 39);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 12;
            lblNombre.Text = "Nombre:";
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(482, 125);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(40, 20);
            lblPlan.TabIndex = 13;
            lblPlan.Text = "Plan:";
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(453, 68);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 14;
            lblEmpresa.Text = "Empresa:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(19, 157);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(152, 20);
            lblFechaNacimiento.TabIndex = 15;
            lblFechaNacimiento.Text = "Fecha de Nacimiento:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(528, 39);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 16;
            lblApellido.Text = "Apellido:";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Location = new Point(19, 39);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(38, 20);
            lblDni.TabIndex = 17;
            lblDni.Text = "DNI:";
            // 
            // grbOpcionales
            // 
            grbOpcionales.Controls.Add(lblObraSocial);
            grbOpcionales.Controls.Add(dtpFechaNacimiento);
            grbOpcionales.Controls.Add(txtTelefono);
            grbOpcionales.Controls.Add(lblFechaNacimiento);
            grbOpcionales.Controls.Add(txtMail);
            grbOpcionales.Controls.Add(lblEmpresa);
            grbOpcionales.Controls.Add(cmbEmpresa);
            grbOpcionales.Controls.Add(lblPlan);
            grbOpcionales.Controls.Add(cmbPlan);
            grbOpcionales.Controls.Add(lblTelefono);
            grbOpcionales.Controls.Add(lblMail);
            grbOpcionales.Location = new Point(12, 118);
            grbOpcionales.Name = "grbOpcionales";
            grbOpcionales.Size = new Size(776, 218);
            grbOpcionales.TabIndex = 18;
            grbOpcionales.TabStop = false;
            grbOpcionales.Text = "Datos Opcionales";
            // 
            // lblObraSocial
            // 
            lblObraSocial.AutoSize = true;
            lblObraSocial.Location = new Point(550, 35);
            lblObraSocial.Name = "lblObraSocial";
            lblObraSocial.Size = new Size(89, 20);
            lblObraSocial.TabIndex = 19;
            lblObraSocial.Text = "Obra Social:";
            // 
            // grbObligatorio
            // 
            grbObligatorio.Controls.Add(lblDni);
            grbObligatorio.Controls.Add(txtDni);
            grbObligatorio.Controls.Add(lblApellido);
            grbObligatorio.Controls.Add(lblNombre);
            grbObligatorio.Controls.Add(txtNombre);
            grbObligatorio.Controls.Add(txtApellido);
            grbObligatorio.Location = new Point(12, 24);
            grbObligatorio.Name = "grbObligatorio";
            grbObligatorio.Size = new Size(776, 88);
            grbObligatorio.TabIndex = 0;
            grbObligatorio.TabStop = false;
            grbObligatorio.Text = "Datos Obligatorios";
            // 
            // FormAltaRapidaPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 403);
            Controls.Add(grbObligatorio);
            Controls.Add(grbOpcionales);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Name = "FormAltaRapidaPaciente";
            Text = "Registro Rápido de Paciente";
            Load += FormAltaRapidaPaciente_Load;
            grbOpcionales.ResumeLayout(false);
            grbOpcionales.PerformLayout();
            grbObligatorio.ResumeLayout(false);
            grbObligatorio.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtMail;
        private TextBox txtApellido;
        private TextBox txtDni;
        private DateTimePicker dtpFechaNacimiento;
        private ComboBox cmbEmpresa;
        private ComboBox cmbPlan;
        private Button btnVolver;
        private Button btnGuardar;
        private Label lblMail;
        private Label lblTelefono;
        private Label lblNombre;
        private Label lblPlan;
        private Label lblEmpresa;
        private Label lblFechaNacimiento;
        private Label lblApellido;
        private Label lblDni;
        private GroupBox grbOpcionales;
        private GroupBox grbObligatorio;
        private Label lblObraSocial;
    }
}