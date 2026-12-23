namespace Vista
{
    partial class FormEliminarEstadoPaciente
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
            dgvEstados = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEstados).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(304, 364);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(185, 39);
            btnVolver.TabIndex = 63;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(232, 22);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 62;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(142, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 61;
            lblNombre.Text = "Nombre:";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(78, 364);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(185, 39);
            btnEliminar.TabIndex = 60;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvEstados
            // 
            dgvEstados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstados.Columns.AddRange(new DataGridViewColumn[] { Column2 });
            dgvEstados.Location = new Point(12, 76);
            dgvEstados.Name = "dgvEstados";
            dgvEstados.RowHeadersWidth = 51;
            dgvEstados.Size = new Size(535, 267);
            dgvEstados.TabIndex = 59;
            dgvEstados.CellClick += dgvEstados_CellClick;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // FormEliminarEstadoPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 415);
            Controls.Add(btnVolver);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnEliminar);
            Controls.Add(dgvEstados);
            Name = "FormEliminarEstadoPaciente";
            Text = "Eliminar Estado de Paciente";
            Load += FormEliminarEstadoPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnEliminar;
        private DataGridView dgvEstados;
        private DataGridViewTextBoxColumn Column2;
    }
}