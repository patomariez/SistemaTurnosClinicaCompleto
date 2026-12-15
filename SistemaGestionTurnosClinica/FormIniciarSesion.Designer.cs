namespace Vista
{
    partial class FormIniciarSesion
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
            btnIniciarSesion = new Button();
            btnOlvideMiContraseña = new Button();
            btnRegistrarme = new Button();
            lblUsuario = new Label();
            lblContraseña = new Label();
            txtContraseña = new TextBox();
            txtUsuario = new TextBox();
            SuspendLayout();
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.Location = new Point(30, 148);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(145, 37);
            btnIniciarSesion.TabIndex = 0;
            btnIniciarSesion.Text = "Iniciar Sesión";
            btnIniciarSesion.UseVisualStyleBackColor = true;
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            // 
            // btnOlvideMiContraseña
            // 
            btnOlvideMiContraseña.Location = new Point(284, 33);
            btnOlvideMiContraseña.Name = "btnOlvideMiContraseña";
            btnOlvideMiContraseña.Size = new Size(126, 59);
            btnOlvideMiContraseña.TabIndex = 1;
            btnOlvideMiContraseña.Text = "Olvidé mi Contraseña";
            btnOlvideMiContraseña.UseVisualStyleBackColor = true;
            btnOlvideMiContraseña.Click += btnOlvideMiContraseña_Click;
            // 
            // btnRegistrarme
            // 
            btnRegistrarme.Location = new Point(233, 148);
            btnRegistrarme.Name = "btnRegistrarme";
            btnRegistrarme.Size = new Size(145, 37);
            btnRegistrarme.TabIndex = 2;
            btnRegistrarme.Text = "Registrarme";
            btnRegistrarme.UseVisualStyleBackColor = true;
            btnRegistrarme.Click += btnRegistrarme_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(41, 24);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario:";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(17, 72);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(86, 20);
            lblContraseña.TabIndex = 4;
            lblContraseña.Text = "Contraseña:";
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(109, 69);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(125, 27);
            txtContraseña.TabIndex = 5;
            txtContraseña.UseSystemPasswordChar = true;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(109, 21);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 27);
            txtUsuario.TabIndex = 6;
            // 
            // FormIniciarSesion
            // 
            AcceptButton = btnIniciarSesion;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(422, 197);
            Controls.Add(txtUsuario);
            Controls.Add(txtContraseña);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Controls.Add(btnRegistrarme);
            Controls.Add(btnOlvideMiContraseña);
            Controls.Add(btnIniciarSesion);
            MaximizeBox = false;
            Name = "FormIniciarSesion";
            Text = "Iniciar Sesion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciarSesion;
        private Button btnOlvideMiContraseña;
        private Button btnRegistrarme;
        private Label lblUsuario;
        private Label lblContraseña;
        private TextBox txtContraseña;
        private TextBox txtUsuario;
    }
}