namespace Vista
{
    partial class FormAgregarFormulario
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
            cmbModulo = new ComboBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblModulo = new Label();
            btnVolver = new Button();
            btnAgregar = new Button();
            SuspendLayout();
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(137, 87);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(151, 28);
            cmbModulo.TabIndex = 19;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(137, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 16;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(51, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 15;
            lblNombre.Text = "Nombre:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(54, 87);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 12;
            lblModulo.Text = "Módulo:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(195, 151);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(20, 151);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(116, 34);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FormAgregarFormulario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(331, 201);
            Controls.Add(cmbModulo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblModulo);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarFormulario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Formulario";
            Load += FormAgregarFormulario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbModulo;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblModulo;
        private Button btnVolver;
        private Button btnAgregar;
    }
}