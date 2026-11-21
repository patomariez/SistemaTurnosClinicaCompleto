namespace Vista
{
    partial class FormEliminarTipoMovimiento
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
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnEliminar = new Button();
            dgvTiposMovimiento = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTiposMovimiento).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(304, 375);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 38;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(232, 33);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 37;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(142, 36);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 36;
            lblNombre.Text = "Nombre:";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(78, 375);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(185, 39);
            btnEliminar.TabIndex = 35;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvTiposMovimiento
            // 
            dgvTiposMovimiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiposMovimiento.Columns.AddRange(new DataGridViewColumn[] { Column2 });
            dgvTiposMovimiento.Location = new Point(12, 87);
            dgvTiposMovimiento.Name = "dgvTiposMovimiento";
            dgvTiposMovimiento.RowHeadersWidth = 51;
            dgvTiposMovimiento.Size = new Size(535, 267);
            dgvTiposMovimiento.TabIndex = 34;
            dgvTiposMovimiento.CellClick += dgvTiposMovimiento_CellClick;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // FormEliminarTipoMovimiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(577, 446);
            Controls.Add(btnVolver);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnEliminar);
            Controls.Add(dgvTiposMovimiento);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEliminarTipoMovimiento";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Eliminar Tipo de Movimiento";
            Load += FormEliminarTipoMovimiento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTiposMovimiento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnEliminar;
        private DataGridView dgvTiposMovimiento;
        private DataGridViewTextBoxColumn Column2;
    }
}