namespace SistemaGestionTurnosClinica
{
    partial class FormModificarTipoSanguineo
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
            dgvTiposSanguineo = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            btnVolver = new Button();
            lblFactor = new Label();
            lblGrupo = new Label();
            txtGrupo = new TextBox();
            cmbFactor = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvTiposSanguineo).BeginInit();
            SuspendLayout();
            // 
            // dgvTiposSanguineo
            // 
            dgvTiposSanguineo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiposSanguineo.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dgvTiposSanguineo.Location = new Point(23, 23);
            dgvTiposSanguineo.Name = "dgvTiposSanguineo";
            dgvTiposSanguineo.RowHeadersWidth = 51;
            dgvTiposSanguineo.Size = new Size(452, 188);
            dgvTiposSanguineo.TabIndex = 0;
            dgvTiposSanguineo.CellClick += dgvTiposSanguineo_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Grupo";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Factor";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(527, 167);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(627, 167);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblFactor
            // 
            lblFactor.AutoSize = true;
            lblFactor.Location = new Point(537, 67);
            lblFactor.Name = "lblFactor";
            lblFactor.Size = new Size(52, 20);
            lblFactor.TabIndex = 4;
            lblFactor.Text = "Factor:";
            // 
            // lblGrupo
            // 
            lblGrupo.AutoSize = true;
            lblGrupo.Location = new Point(536, 27);
            lblGrupo.Name = "lblGrupo";
            lblGrupo.Size = new Size(53, 20);
            lblGrupo.TabIndex = 5;
            lblGrupo.Text = "Grupo:";
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(604, 24);
            txtGrupo.MaxLength = 2;
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(47, 27);
            txtGrupo.TabIndex = 6;
            // 
            // cmbFactor
            // 
            cmbFactor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFactor.FormattingEnabled = true;
            cmbFactor.Items.AddRange(new object[] { "+", "-" });
            cmbFactor.Location = new Point(604, 67);
            cmbFactor.Name = "cmbFactor";
            cmbFactor.Size = new Size(47, 28);
            cmbFactor.TabIndex = 7;
            // 
            // FormModificarTipoSanguineo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(788, 237);
            Controls.Add(cmbFactor);
            Controls.Add(txtGrupo);
            Controls.Add(lblGrupo);
            Controls.Add(lblFactor);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(dgvTiposSanguineo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarTipoSanguineo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormModificarTipoSanguineo";
            Load += FormModificarTipoSanguineo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTiposSanguineo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTiposSanguineo;
        private Button btnGuardar;
        private Button btnVolver;
        private Label lblFactor;
        private Label lblGrupo;
        private TextBox txtGrupo;
        private ComboBox cmbFactor;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}