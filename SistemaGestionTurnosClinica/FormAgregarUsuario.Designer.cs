namespace SistemaGestionTurnosClinica
{
    partial class FormAgregarUsuario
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
            lblUsuario = new Label();
            lblMail = new Label();
            lblTelefono = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            txtUsuario = new TextBox();
            txtMail = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtTelefono = new TextBox();
            btnRegistrar = new Button();
            btnVolver = new Button();
            lblContraseña = new Label();
            lblConfirmarContraseña = new Label();
            txtConfirmarContraseña = new TextBox();
            txtContraseña = new TextBox();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(287, 114);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(294, 58);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(41, 20);
            lblMail.TabIndex = 1;
            lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(22, 114);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(23, 65);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 3;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(25, 24);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(355, 111);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 5;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(341, 58);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(237, 27);
            txtMail.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(124, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 7;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(124, 62);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 8;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(124, 107);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 9;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(184, 263);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(341, 263);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(68, 167);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(86, 20);
            lblContraseña.TabIndex = 12;
            lblContraseña.Text = "Contraseña:";
            // 
            // lblConfirmarContraseña
            // 
            lblConfirmarContraseña.AutoSize = true;
            lblConfirmarContraseña.Location = new Point(22, 213);
            lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            lblConfirmarContraseña.Size = new Size(156, 20);
            lblConfirmarContraseña.TabIndex = 13;
            lblConfirmarContraseña.Text = "Confirmar Contraseña:";
            // 
            // txtConfirmarContraseña
            // 
            txtConfirmarContraseña.Location = new Point(184, 213);
            txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            txtConfirmarContraseña.Size = new Size(204, 27);
            txtConfirmarContraseña.TabIndex = 14;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(184, 167);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(204, 27);
            txtContraseña.TabIndex = 15;
            // 
            // FormAgregarUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(642, 315);
            Controls.Add(txtContraseña);
            Controls.Add(txtConfirmarContraseña);
            Controls.Add(lblConfirmarContraseña);
            Controls.Add(lblContraseña);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrar);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtMail);
            Controls.Add(txtUsuario);
            Controls.Add(lblNombre);
            Controls.Add(lblApellido);
            Controls.Add(lblTelefono);
            Controls.Add(lblMail);
            Controls.Add(lblUsuario);
            Name = "FormAgregarUsuario";
            Text = "Registrar Usuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblMail;
        private Label lblTelefono;
        private Label lblApellido;
        private Label lblNombre;
        private TextBox txtUsuario;
        private TextBox txtMail;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private Button btnRegistrar;
        private Button btnVolver;
        private Label lblContraseña;
        private Label lblConfirmarContraseña;
        private TextBox txtConfirmarContraseña;
        private TextBox txtContraseña;
    }
}