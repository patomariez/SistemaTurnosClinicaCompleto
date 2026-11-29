namespace Vista
{
    partial class FormModificarFormulario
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
            btnGuardar = new Button();
            btnFiltrar = new Button();
            btnTodos = new Button();
            dgvFormularios = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvFormularios).BeginInit();
            SuspendLayout();
            // 
            // cmbModulo
            // 
            cmbModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Location = new Point(127, 62);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(151, 28);
            cmbModulo.TabIndex = 53;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(127, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 27);
            txtNombre.TabIndex = 50;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(41, 27);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 49;
            lblNombre.Text = "Nombre:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(44, 62);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(64, 20);
            lblModulo.TabIndex = 46;
            lblModulo.Text = "Módulo:";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(255, 391);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(116, 34);
            btnVolver.TabIndex = 45;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(80, 391);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(116, 34);
            btnGuardar.TabIndex = 44;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(333, 10);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(115, 37);
            btnFiltrar.TabIndex = 43;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(333, 53);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(115, 37);
            btnTodos.TabIndex = 42;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvFormularios
            // 
            dgvFormularios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFormularios.Columns.AddRange(new DataGridViewColumn[] { Column2, Column4 });
            dgvFormularios.Location = new Point(11, 107);
            dgvFormularios.Name = "dgvFormularios";
            dgvFormularios.RowHeadersWidth = 51;
            dgvFormularios.Size = new Size(437, 267);
            dgvFormularios.TabIndex = 41;
            dgvFormularios.CellClick += dgvFormularios_CellClick;
            dgvFormularios.CellFormatting += dgvFormularios_CellFormatting;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Módulo";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // FormModificarFormulario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 437);
            Controls.Add(cmbModulo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblModulo);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(btnFiltrar);
            Controls.Add(btnTodos);
            Controls.Add(dgvFormularios);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormModificarFormulario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar Formulario";
            Load += FormModificarFormulario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFormularios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbModulo;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblModulo;
        private Button btnVolver;
        private Button btnGuardar;
        private Button btnFiltrar;
        private Button btnTodos;
        private DataGridView dgvFormularios;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
    }
}