namespace SistemaGestionTurnosClinica
{
    partial class FormAgregarTipoSanguineo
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
            cmbFactor = new ComboBox();
            txtGrupo = new TextBox();
            lblGrupo = new Label();
            lblFactor = new Label();
            btnVolver = new Button();
            btnAgregar = new Button();
            SuspendLayout();
            // 
            // cmbFactor
            // 
            cmbFactor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFactor.FormattingEnabled = true;
            cmbFactor.Items.AddRange(new object[] { "+", "-" });
            cmbFactor.Location = new Point(120, 71);
            cmbFactor.Name = "cmbFactor";
            cmbFactor.Size = new Size(47, 28);
            cmbFactor.TabIndex = 14;
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(120, 28);
            txtGrupo.MaxLength = 2;
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(47, 27);
            txtGrupo.TabIndex = 13;
            // 
            // lblGrupo
            // 
            lblGrupo.AutoSize = true;
            lblGrupo.Location = new Point(52, 31);
            lblGrupo.Name = "lblGrupo";
            lblGrupo.Size = new Size(53, 20);
            lblGrupo.TabIndex = 12;
            lblGrupo.Text = "Grupo:";
            // 
            // lblFactor
            // 
            lblFactor.AutoSize = true;
            lblFactor.Location = new Point(53, 71);
            lblFactor.Name = "lblFactor";
            lblFactor.Size = new Size(52, 20);
            lblFactor.TabIndex = 11;
            lblFactor.Text = "Factor:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(138, 128);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(38, 128);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FormAgregarTipoSanguineo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(271, 181);
            Controls.Add(cmbFactor);
            Controls.Add(txtGrupo);
            Controls.Add(lblGrupo);
            Controls.Add(lblFactor);
            Controls.Add(btnVolver);
            Controls.Add(btnAgregar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarTipoSanguineo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Tipo Sanguineo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFactor;
        private TextBox txtGrupo;
        private Label lblGrupo;
        private Label lblFactor;
        private Button btnVolver;
        private Button btnAgregar;
    }
}