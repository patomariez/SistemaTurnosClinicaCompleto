namespace SistemaGestionTurnosClinica
{
    partial class FormReprogramarTurno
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
            lblTurnoActual = new Label();
            lblFecha = new Label();
            lblFechaActual = new Label();
            lblHora = new Label();
            lblNuevaFecha = new Label();
            lblHoraActual = new Label();
            lblHorariosDisponibles = new Label();
            dgvHoras = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            dtpFecha = new DateTimePicker();
            btnConfirmarReprogramacion = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            SuspendLayout();
            // 
            // lblTurnoActual
            // 
            lblTurnoActual.AutoSize = true;
            lblTurnoActual.Location = new Point(16, 25);
            lblTurnoActual.Name = "lblTurnoActual";
            lblTurnoActual.Size = new Size(94, 20);
            lblTurnoActual.TabIndex = 0;
            lblTurnoActual.Text = "Turno actual:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(16, 66);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // lblFechaActual
            // 
            lblFechaActual.AutoSize = true;
            lblFechaActual.Location = new Point(93, 66);
            lblFechaActual.Name = "lblFechaActual";
            lblFechaActual.Size = new Size(163, 20);
            lblFechaActual.TabIndex = 2;
            lblFechaActual.Text = "(fecha del turno actual)";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(16, 104);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(45, 20);
            lblHora.TabIndex = 3;
            lblHora.Text = "Hora:";
            // 
            // lblNuevaFecha
            // 
            lblNuevaFecha.AutoSize = true;
            lblNuevaFecha.Location = new Point(16, 173);
            lblNuevaFecha.Name = "lblNuevaFecha";
            lblNuevaFecha.Size = new Size(94, 20);
            lblNuevaFecha.TabIndex = 4;
            lblNuevaFecha.Text = "Nueva fecha:";
            // 
            // lblHoraActual
            // 
            lblHoraActual.AutoSize = true;
            lblHoraActual.Location = new Point(93, 104);
            lblHoraActual.Name = "lblHoraActual";
            lblHoraActual.Size = new Size(157, 20);
            lblHoraActual.TabIndex = 5;
            lblHoraActual.Text = "(hora del turno actual)";
            // 
            // lblHorariosDisponibles
            // 
            lblHorariosDisponibles.AutoSize = true;
            lblHorariosDisponibles.Location = new Point(16, 227);
            lblHorariosDisponibles.Name = "lblHorariosDisponibles";
            lblHorariosDisponibles.Size = new Size(149, 20);
            lblHorariosDisponibles.TabIndex = 6;
            lblHorariosDisponibles.Text = "Horarios disponibles:";
            // 
            // dgvHoras
            // 
            dgvHoras.AllowUserToAddRows = false;
            dgvHoras.AllowUserToDeleteRows = false;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { Column1 });
            dgvHoras.Location = new Point(183, 227);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.ReadOnly = true;
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoras.Size = new Size(195, 188);
            dgvHoras.TabIndex = 7;
            dgvHoras.CellClick += dgvHoras_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Hora";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(131, 173);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(280, 27);
            dtpFecha.TabIndex = 8;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // btnConfirmarReprogramacion
            // 
            btnConfirmarReprogramacion.Location = new Point(50, 450);
            btnConfirmarReprogramacion.Name = "btnConfirmarReprogramacion";
            btnConfirmarReprogramacion.Size = new Size(200, 40);
            btnConfirmarReprogramacion.TabIndex = 9;
            btnConfirmarReprogramacion.Text = "Confirmar Reprogramación";
            btnConfirmarReprogramacion.UseVisualStyleBackColor = true;
            btnConfirmarReprogramacion.Click += btnConfirmarReprogramacion_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(317, 456);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormReprogramarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(468, 518);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarReprogramacion);
            Controls.Add(dtpFecha);
            Controls.Add(dgvHoras);
            Controls.Add(lblHorariosDisponibles);
            Controls.Add(lblHoraActual);
            Controls.Add(lblNuevaFecha);
            Controls.Add(lblHora);
            Controls.Add(lblFechaActual);
            Controls.Add(lblFecha);
            Controls.Add(lblTurnoActual);
            Name = "FormReprogramarTurno";
            Text = "Reprogramar Turno";
            Load += FormReprogramarTurno_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTurnoActual;
        private Label lblFecha;
        private Label lblFechaActual;
        private Label lblHora;
        private Label lblNuevaFecha;
        private Label lblHoraActual;
        private Label lblHorariosDisponibles;
        private DataGridView dgvHoras;
        private DateTimePicker dtpFecha;
        private Button btnConfirmarReprogramacion;
        private DataGridViewTextBoxColumn Column1;
        private Button btnVolver;
    }
}