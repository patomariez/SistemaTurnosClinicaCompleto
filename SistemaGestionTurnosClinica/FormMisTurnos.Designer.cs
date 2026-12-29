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
            panel1 = new Panel();
            btnCancelarTurno = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Format = DateTimePickerFormat.Short;
            dtpFechaDesde.Location = new Point(113, 18);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(128, 27);
            dtpFechaDesde.TabIndex = 0;
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Format = DateTimePickerFormat.Short;
            dtpFechaHasta.Location = new Point(369, 18);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(128, 27);
            dtpFechaHasta.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuscar.Location = new Point(553, 16);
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
            lblFechaHasta.Location = new Point(274, 23);
            lblFechaHasta.Name = "lblFechaHasta";
            lblFechaHasta.Size = new Size(89, 20);
            lblFechaHasta.TabIndex = 3;
            lblFechaHasta.Text = "Fecha hasta:";
            // 
            // lblFechaDesde
            // 
            lblFechaDesde.AutoSize = true;
            lblFechaDesde.Location = new Point(13, 23);
            lblFechaDesde.Name = "lblFechaDesde";
            lblFechaDesde.Size = new Size(94, 20);
            lblFechaDesde.TabIndex = 4;
            lblFechaDesde.Text = "Fecha desde:";
            // 
            // dgvTurnos
            // 
            dgvTurnos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvTurnos.Location = new Point(3, 90);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.Size = new Size(792, 261);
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
            btnReprogramarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReprogramarTurno.Location = new Point(209, 370);
            btnReprogramarTurno.Name = "btnReprogramarTurno";
            btnReprogramarTurno.Size = new Size(184, 36);
            btnReprogramarTurno.TabIndex = 7;
            btnReprogramarTurno.Text = "Reprogramar Turno";
            btnReprogramarTurno.UseVisualStyleBackColor = true;
            btnReprogramarTurno.Click += btnReprogramarTurno_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVolver.Location = new Point(625, 370);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(152, 36);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiar.Location = new Point(680, 16);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnConfirmarTurno
            // 
            btnConfirmarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnConfirmarTurno.Location = new Point(21, 370);
            btnConfirmarTurno.Name = "btnConfirmarTurno";
            btnConfirmarTurno.Size = new Size(182, 36);
            btnConfirmarTurno.TabIndex = 10;
            btnConfirmarTurno.Text = "Confirmar Turno";
            btnConfirmarTurno.UseVisualStyleBackColor = true;
            btnConfirmarTurno.Click += btnConfirmarTurno_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(dtpFechaDesde);
            panel1.Controls.Add(dtpFechaHasta);
            panel1.Controls.Add(lblFechaHasta);
            panel1.Controls.Add(lblFechaDesde);
            panel1.Controls.Add(btnBuscar);
            panel1.Location = new Point(3, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(792, 60);
            panel1.TabIndex = 11;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Location = new Point(399, 371);
            btnCancelarTurno.Name = "btnCancelarTurno";
            btnCancelarTurno.Size = new Size(184, 34);
            btnCancelarTurno.TabIndex = 12;
            btnCancelarTurno.Text = "Cancelar Turno";
            btnCancelarTurno.UseVisualStyleBackColor = true;
            btnCancelarTurno.Click += btnCancelarTurno_Click;
            // 
            // FormMisTurnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(801, 420);
            Controls.Add(btnCancelarTurno);
            Controls.Add(panel1);
            Controls.Add(btnConfirmarTurno);
            Controls.Add(btnVolver);
            Controls.Add(btnReprogramarTurno);
            Controls.Add(dgvTurnos);
            MaximizeBox = false;
            Name = "FormMisTurnos";
            Text = "Mis Turnos";
            Load += FormMisTurnos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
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
        private Panel panel1;
        private Button btnCancelarTurno;
    }
}