namespace SistemaGestionTurnosClinica
{
    partial class FormMisTurnos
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
            dtpFechaDesde = new DateTimePicker();
            dtpFechaHasta = new DateTimePicker();
            btnBuscar = new Button();
            lblFechaHasta = new Label();
            lblFechaDesde = new Label();
            dgvTurnos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnReprogramarTurno = new Button();
            btnVolver = new Button();
            btnLimpiar = new Button();
            btnConfirmarTurno = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Location = new Point(148, 31);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(278, 27);
            dtpFechaDesde.TabIndex = 0;
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Location = new Point(148, 90);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(278, 27);
            dtpFechaHasta.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(465, 36);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblFechaHasta
            // 
            lblFechaHasta.AutoSize = true;
            lblFechaHasta.Location = new Point(31, 90);
            lblFechaHasta.Name = "lblFechaHasta";
            lblFechaHasta.Size = new Size(89, 20);
            lblFechaHasta.TabIndex = 3;
            lblFechaHasta.Text = "Fecha hasta:";
            // 
            // lblFechaDesde
            // 
            lblFechaDesde.AutoSize = true;
            lblFechaDesde.Location = new Point(26, 36);
            lblFechaDesde.Name = "lblFechaDesde";
            lblFechaDesde.Size = new Size(94, 20);
            lblFechaDesde.TabIndex = 4;
            lblFechaDesde.Text = "Fecha desde:";
            // 
            // dgvTurnos
            // 
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvTurnos.Location = new Point(26, 153);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.Size = new Size(736, 188);
            dgvTurnos.TabIndex = 5;
            dgvTurnos.CellClick += dgvTurnos_CellClick;
            dgvTurnos.CellFormatting += dgvTurnos_CellFormatting;
            // 
            // Column1
            // 
            Column1.HeaderText = "Fecha";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Hora";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Médico";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Especialidad";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // btnReprogramarTurno
            // 
            btnReprogramarTurno.Location = new Point(250, 370);
            btnReprogramarTurno.Name = "btnReprogramarTurno";
            btnReprogramarTurno.Size = new Size(184, 47);
            btnReprogramarTurno.TabIndex = 7;
            btnReprogramarTurno.Text = "Reprogramar Turno";
            btnReprogramarTurno.UseVisualStyleBackColor = true;
            btnReprogramarTurno.Click += btnReprogramarTurno_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(594, 370);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(152, 47);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(465, 76);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Location = new Point(45, 370);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(182, 47);
            btnConfirmarTurno.TabIndex = 10;
            btnConfirmarTurno.Text = "Confirmar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // FormMisTurnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(800, 440);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(btnLimpiar);
            Controls.Add(btnVolver);
            Controls.Add(btnReprogramarTurno);
            Controls.Add(dgvTurnos);
            Controls.Add(lblFechaDesde);
            Controls.Add(lblFechaHasta);
            Controls.Add(btnBuscar);
            Controls.Add(dtpFechaHasta);
            Controls.Add(dtpFechaDesde);
            Name = "FormMisTurnos";
            Text = "Mis Turnos";
            Load += FormMisTurnos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFechaDesde;
        private DateTimePicker dtpFechaHasta;
        private Button btnBuscar;
        private Label lblFechaHasta;
        private Label lblFechaDesde;
        private DataGridView dgvTurnos;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnReprogramarTurno;
        private Button btnVolver;
        private Button btnLimpiar;
        private Button btnConfirmarTurno;
    }
}