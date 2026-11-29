namespace SistemaGestionTurnosClinica
{
    partial class FormAgregarPlanObraSocial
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
            btnVolver = new Button();
            txtDescuento = new TextBox();
            lblDescuento = new Label();
            btnAgregar = new Button();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblEmpresa = new Label();
            cmbEmpresa = new ComboBox();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(330, 168);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 39;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(275, 97);
            txtDescuento.MaxLength = 10;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(125, 27);
            txtDescuento.TabIndex = 36;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(171, 104);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(82, 20);
            lblDescuento.TabIndex = 35;
            lblDescuento.Text = "Descuento:";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(68, 168);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(185, 39);
            btnAgregar.TabIndex = 34;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(360, 34);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 33;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(287, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 32;
            lblNombre.Text = "Nombre:";
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(20, 37);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(69, 20);
            lblEmpresa.TabIndex = 31;
            lblEmpresa.Text = "Empresa:";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(111, 34);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(151, 28);
            cmbEmpresa.TabIndex = 30;
            // 
            // FormAgregarPlanObraSocial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(612, 230);
            Controls.Add(btnVolver);
            Controls.Add(txtDescuento);
            Controls.Add(lblDescuento);
            Controls.Add(btnAgregar);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblEmpresa);
            Controls.Add(cmbEmpresa);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarPlanObraSocial";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Plan de ObraSocial";
            Load += FormAgregarPlanObraSocial_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private TextBox txtDescuento;
        private Label lblDescuento;
        private Button btnAgregar;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblEmpresa;
        private ComboBox cmbEmpresa;
    }
}