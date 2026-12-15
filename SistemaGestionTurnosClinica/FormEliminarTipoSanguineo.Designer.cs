namespace SistemaGestionTurnosClinica
{
    partial class FormEliminarTipoSanguineo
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
            btnEliminar = new Button();
            dgvTiposSanguineo = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTiposSanguineo).BeginInit();
            SuspendLayout();
            // 
            // cmbFactor
            // 
            cmbFactor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFactor.FormattingEnabled = true;
            cmbFactor.Items.AddRange(new object[] { "+", "-" });
            cmbFactor.Location = new Point(601, 95);
            cmbFactor.Name = "cmbFactor";
            cmbFactor.Size = new Size(47, 28);
            cmbFactor.TabIndex = 14;
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(601, 52);
            txtGrupo.MaxLength = 2;
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(47, 27);
            txtGrupo.TabIndex = 13;
            // 
            // lblGrupo
            // 
            lblGrupo.AutoSize = true;
            lblGrupo.Location = new Point(533, 55);
            lblGrupo.Name = "lblGrupo";
            lblGrupo.Size = new Size(53, 20);
            lblGrupo.TabIndex = 12;
            lblGrupo.Text = "Grupo:";
            // 
            // lblFactor
            // 
            lblFactor.AutoSize = true;
            lblFactor.Location = new Point(534, 95);
            lblFactor.Name = "lblFactor";
            lblFactor.Size = new Size(52, 20);
            lblFactor.TabIndex = 11;
            lblFactor.Text = "Factor:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(634, 155);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(534, 155);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvTiposSanguineo
            // 
            dgvTiposSanguineo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTiposSanguineo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiposSanguineo.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dgvTiposSanguineo.Location = new Point(23, 29);
            dgvTiposSanguineo.Name = "dgvTiposSanguineo";
            dgvTiposSanguineo.RowHeadersWidth = 51;
            dgvTiposSanguineo.Size = new Size(450, 188);
            dgvTiposSanguineo.TabIndex = 8;
            dgvTiposSanguineo.CellClick += dgvTiposSanguineo_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Grupo";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Factor";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // FormEliminarTipoSanguineo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(745, 245);
            Controls.Add(cmbFactor);
            Controls.Add(txtGrupo);
            Controls.Add(lblGrupo);
            Controls.Add(lblFactor);
            Controls.Add(btnVolver);
            Controls.Add(btnEliminar);
            Controls.Add(dgvTiposSanguineo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarTipoSanguineo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Tipo Sanguineo";
            Load += FormEliminarTipoSanguineo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTiposSanguineo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFactor;
        private TextBox txtGrupo;
        private Label lblGrupo;
        private Label lblFactor;
        private Button btnVolver;
        private Button btnEliminar;
        private DataGridView dgvTiposSanguineo;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}