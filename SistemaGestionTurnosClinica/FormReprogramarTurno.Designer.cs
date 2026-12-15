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
            lblFechaHora = new Label();
            lblFechaHoraActual = new Label();
            lblNuevaFecha = new Label();
            lblHorariosDisponibles = new Label();
            dgvHoras = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            dtpFecha = new DateTimePicker();
            btnConfirmarReprogramacion = new Button();
            btnVolver = new Button();
            panel1 = new Panel();
            lblProfesional = new Label();
            lblProfesionalActual = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHoras).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTurnoActual
            // 
            lblTurnoActual.AutoSize = true;
            lblTurnoActual.Location = new Point(51, 11);
            lblTurnoActual.Name = "lblTurnoActual";
            lblTurnoActual.Size = new Size(94, 20);
            lblTurnoActual.TabIndex = 0;
            lblTurnoActual.Text = "Turno actual:";
            // 
            // lblFechaHora
            // 
            lblFechaHora.AutoSize = true;
            lblFechaHora.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaHora.Location = new Point(9, 40);
            lblFechaHora.Name = "lblFechaHora";
            lblFechaHora.Size = new Size(103, 20);
            lblFechaHora.TabIndex = 1;
            lblFechaHora.Text = "Fecha y Hora:";
            // 
            // lblFechaHoraActual
            // 
            lblFechaHoraActual.AutoSize = true;
            lblFechaHoraActual.Location = new Point(113, 40);
            lblFechaHoraActual.Name = "lblFechaHoraActual";
            lblFechaHoraActual.Size = new Size(208, 20);
            lblFechaHoraActual.TabIndex = 2;
            lblFechaHoraActual.Text = "(fecha y hora del turno actual)";
            // 
            // lblNuevaFecha
            // 
            lblNuevaFecha.AutoSize = true;
            lblNuevaFecha.Location = new Point(16, 138);
            lblNuevaFecha.Name = "lblNuevaFecha";
            lblNuevaFecha.Size = new Size(94, 20);
            lblNuevaFecha.TabIndex = 4;
            lblNuevaFecha.Text = "Nueva fecha:";
            // 
            // lblHorariosDisponibles
            // 
            lblHorariosDisponibles.AutoSize = true;
            lblHorariosDisponibles.Location = new Point(16, 186);
            lblHorariosDisponibles.Name = "lblHorariosDisponibles";
            lblHorariosDisponibles.Size = new Size(149, 20);
            lblHorariosDisponibles.TabIndex = 6;
            lblHorariosDisponibles.Text = "Horarios disponibles:";
            // 
            // dgvHoras
            // 
            dgvHoras.AllowUserToAddRows = false;
            dgvHoras.AllowUserToDeleteRows = false;
            dgvHoras.BackgroundColor = Color.White;
            dgvHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoras.Columns.AddRange(new DataGridViewColumn[] { Column1 });
            dgvHoras.Location = new Point(16, 223);
            dgvHoras.Name = "dgvHoras";
            dgvHoras.ReadOnly = true;
            dgvHoras.RowHeadersWidth = 51;
            dgvHoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoras.Size = new Size(418, 188);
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
            dtpFecha.Location = new Point(130, 138);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(274, 27);
            dtpFecha.TabIndex = 8;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // btnConfirmarReprogramacion
            // 
            btnConfirmarReprogramacion.Location = new Point(26, 437);
            btnConfirmarReprogramacion.Name = "btnConfirmarReprogramacion";
            btnConfirmarReprogramacion.Size = new Size(243, 29);
            btnConfirmarReprogramacion.TabIndex = 9;
            btnConfirmarReprogramacion.Text = "Confirmar Reprogramación";
            btnConfirmarReprogramacion.UseVisualStyleBackColor = true;
            btnConfirmarReprogramacion.Click += btnConfirmarReprogramacion_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(310, 437);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblProfesional);
            panel1.Controls.Add(lblProfesionalActual);
            panel1.Controls.Add(lblTurnoActual);
            panel1.Controls.Add(lblFechaHora);
            panel1.Controls.Add(lblFechaHoraActual);
            panel1.Location = new Point(16, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(418, 106);
            panel1.TabIndex = 11;
            // 
            // lblProfesional
            // 
            lblProfesional.AutoSize = true;
            lblProfesional.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfesional.Location = new Point(20, 73);
            lblProfesional.Name = "lblProfesional";
            lblProfesional.Size = new Size(92, 20);
            lblProfesional.TabIndex = 12;
            lblProfesional.Text = "Profesional:";
            // 
            // lblProfesionalActual
            // 
            lblProfesionalActual.AutoSize = true;
            lblProfesionalActual.Location = new Point(113, 73);
            lblProfesionalActual.Name = "lblProfesionalActual";
            lblProfesionalActual.Size = new Size(168, 20);
            lblProfesionalActual.TabIndex = 13;
            lblProfesionalActual.Text = "(médico y especialidad)";
            // 
            // FormReprogramarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(446, 490);
            Controls.Add(panel1);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmarReprogramacion);
            Controls.Add(dtpFecha);
            Controls.Add(dgvHoras);
            Controls.Add(lblHorariosDisponibles);
            Controls.Add(lblNuevaFecha);
            MaximizeBox = false;
            Name = "FormReprogramarTurno";
            Text = "Reprogramar Turno";
            Load += FormReprogramarTurno_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoras).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTurnoActual;
        private Label lblFechaHora;
        private Label lblFechaHoraActual;
        private Label lblNuevaFecha;
        private Label lblHorariosDisponibles;
        private DataGridView dgvHoras;
        private DateTimePicker dtpFecha;
        private Button btnConfirmarReprogramacion;
        private DataGridViewTextBoxColumn Column1;
        private Button btnVolver;
        private Panel panel1;
        private Label lblProfesional;
        private Label lblProfesionalActual;
    }
}