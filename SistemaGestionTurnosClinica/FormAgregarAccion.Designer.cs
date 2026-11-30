namespace Vista
{
    partial class FormAgregarAccion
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
            btnAgregar = new Button();
            btnVolver = new Button();
            lblModulo = new Label();
            lblFormulario = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            cmbFormulario = new ComboBox();
            cmbModulo = new ComboBox();
            SuspendLayout();
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(99, 222);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(116, 34);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(274, 222);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(46, 107);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 2;
            lblModulo.Text = "Módulo:";
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Location = new Point(26, 155);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(84, 20);
            lblFormulario.TabIndex = 3;
            lblFormulario.Text = "Formulario:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(20, 66);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(43, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(129, 23);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 6;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(129, 66);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(344, 27);
            txtDescripcion.TabIndex = 7;
            // 
            // cmbFormulario
            // 
            cmbFormulario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormulario.FormattingEnabled = true;
            cmbFormulario.Location = new Point(129, 155);
            cmbFormulario.Name = "cmbFormulario";
            cmbFormulario.Size = new Size(226, 28);
            cmbFormulario.TabIndex = 8;
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(129, 107);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(226, 28);
            cmbModulo.TabIndex = 9;
            cmbModulo.SelectedIndexChanged += cmbModulo_SelectedIndexChanged;
            // 
            // FormAgregarAccion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(502, 267);
            Controls.Add(cmbModulo);
            Controls.Add(cmbFormulario);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblDescripcion);
            Controls.Add(lblFormulario);
            Controls.Add(lblModulo);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarAccion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Acción";
            Load += FormAgregarAccion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAgregar;
        private Button btnVolver;
        private Label lblModulo;
        private Label lblFormulario;
        private Label lblDescripcion;
        private Label lblNombre;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private ComboBox cmbFormulario;
        private ComboBox cmbModulo;
    }
}