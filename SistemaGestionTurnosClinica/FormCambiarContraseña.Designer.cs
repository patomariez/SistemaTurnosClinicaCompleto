namespace Vista
{
    partial class FormCambiarContraseña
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
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblConfirmarContraseña = new Label();
            lblContraseñaNueva = new Label();
            lblContraseñaActual = new Label();
            txtContraseñaActual = new TextBox();
            txtContraseñaNueva = new TextBox();
            txtConfirmarContraseña = new TextBox();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(67, 156);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(198, 156);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblConfirmarContraseña
            // 
            lblConfirmarContraseña.AutoSize = true;
            lblConfirmarContraseña.Location = new Point(7, 98);
            lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            lblConfirmarContraseña.Size = new Size(156, 20);
            lblConfirmarContraseña.TabIndex = 2;
            lblConfirmarContraseña.Text = "Confirmar Contraseña:";
            // 
            // lblContraseñaNueva
            // 
            lblContraseñaNueva.AutoSize = true;
            lblContraseñaNueva.Location = new Point(31, 53);
            lblContraseñaNueva.Name = "lblContraseñaNueva";
            lblContraseñaNueva.Size = new Size(132, 20);
            lblContraseñaNueva.TabIndex = 3;
            lblContraseñaNueva.Text = "Contraseña Nueva:";
            // 
            // lblContraseñaActual
            // 
            lblContraseñaActual.AutoSize = true;
            lblContraseñaActual.Location = new Point(31, 15);
            lblContraseñaActual.Name = "lblContraseñaActual";
            lblContraseñaActual.Size = new Size(132, 20);
            lblContraseñaActual.TabIndex = 4;
            lblContraseñaActual.Text = "Contraseña Actual:";
            // 
            // txtContraseñaActual
            // 
            txtContraseñaActual.Location = new Point(169, 12);
            txtContraseñaActual.Name = "txtContraseñaActual";
            txtContraseñaActual.Size = new Size(173, 27);
            txtContraseñaActual.TabIndex = 5;
            txtContraseñaActual.UseSystemPasswordChar = true;
            // 
            // txtContraseñaNueva
            // 
            txtContraseñaNueva.Location = new Point(169, 53);
            txtContraseñaNueva.Name = "txtContraseñaNueva";
            txtContraseñaNueva.Size = new Size(173, 27);
            txtContraseñaNueva.TabIndex = 6;
            txtContraseñaNueva.UseSystemPasswordChar = true;
            // 
            // txtConfirmarContraseña
            // 
            txtConfirmarContraseña.Location = new Point(169, 95);
            txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            txtConfirmarContraseña.Size = new Size(173, 27);
            txtConfirmarContraseña.TabIndex = 7;
            txtConfirmarContraseña.UseSystemPasswordChar = true;
            // 
            // FormCambiarContraseña
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(378, 202);
            Controls.Add(txtConfirmarContraseña);
            Controls.Add(txtContraseñaNueva);
            Controls.Add(txtContraseñaActual);
            Controls.Add(lblContraseñaActual);
            Controls.Add(lblContraseñaNueva);
            Controls.Add(lblConfirmarContraseña);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            MaximizeBox = false;
            Name = "FormCambiarContraseña";
            Text = "Cambiar Contraseña";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblConfirmarContraseña;
        private Label lblContraseñaNueva;
        private Label lblContraseñaActual;
        private TextBox txtContraseñaActual;
        private TextBox txtContraseñaNueva;
        private TextBox txtConfirmarContraseña;
    }
}