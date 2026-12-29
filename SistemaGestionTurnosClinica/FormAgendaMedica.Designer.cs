namespace SistemaGestionTurnosClinica
{
    partial class FormAgendaMedica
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
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            dgvTurnos = new DataGridView();
            TurnoId = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnHoy = new Button();
            btnBuscar = new Button();
            btnVolver = new Button();
            btnMarcarAtendido = new Button();
            btnMarcarAusente = new Button();
            btnCancelarTurno = new Button();
            panel1 = new Panel();
            btnLimpiar = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(34, 18);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(90, 14);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(278, 27);
            dtpFecha.TabIndex = 1;
            // 
            // dgvTurnos
            // 
            dgvTurnos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Columns.AddRange(new DataGridViewColumn[] { TurnoId, Column6, Column1, Column2, Column3, Column4 });
            dgvTurnos.Location = new Point(12, 106);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.Size = new Size(829, 198);
            dgvTurnos.TabIndex = 2;
            dgvTurnos.CellClick += dgvTurnos_CellClick;
            dgvTurnos.CellFormatting += dgvTurnos_CellFormatting;
            // 
            // TurnoId
            // 
            TurnoId.DataPropertyName = "TurnoId";
            TurnoId.HeaderText = "TurnoId";
            TurnoId.MinimumWidth = 6;
            TurnoId.Name = "TurnoId";
            TurnoId.ReadOnly = true;
            TurnoId.Visible = false;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "Fecha";
            Column6.HeaderText = "Fecha";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Hora";
            Column1.HeaderText = "Hora";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Paciente";
            Column2.HeaderText = "Paciente";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Especialidad";
            Column3.HeaderText = "Especialidad";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Estado";
            Column4.HeaderText = "Estado";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // btnHoy
            // 
            btnHoy.Location = new Point(609, 15);
            btnHoy.Name = "btnHoy";
            btnHoy.Size = new Size(94, 29);
            btnHoy.TabIndex = 3;
            btnHoy.Text = "Hoy";
            btnHoy.UseVisualStyleBackColor = true;
            btnHoy.Click += btnHoy_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(486, 14);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(98, 29);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVolver.Location = new Point(728, 319);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(113, 49);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnMarcarAtendido
            // 
            btnMarcarAtendido.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMarcarAtendido.Location = new Point(35, 319);
            btnMarcarAtendido.Name = "btnMarcarAtendido";
            btnMarcarAtendido.Size = new Size(177, 49);
            btnMarcarAtendido.TabIndex = 7;
            btnMarcarAtendido.Text = "Atender Paciente";
            btnMarcarAtendido.UseVisualStyleBackColor = true;
            btnMarcarAtendido.Click += btnMarcarAtendido_Click;
            // 
            // btnMarcarAusente
            // 
            btnMarcarAusente.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMarcarAusente.Location = new Point(249, 319);
            btnMarcarAusente.Name = "btnMarcarAusente";
            btnMarcarAusente.Size = new Size(177, 49);
            btnMarcarAusente.TabIndex = 8;
            btnMarcarAusente.Text = "Marcar Ausente";
            btnMarcarAusente.UseVisualStyleBackColor = true;
            btnMarcarAusente.Click += btnMarcarAusente_Click;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Location = new Point(462, 319);
            btnCancelarTurno.Name = "btnCancelarTurno";
            btnCancelarTurno.Size = new Size(177, 49);
            btnCancelarTurno.TabIndex = 9;
            btnCancelarTurno.Text = "Cancelar Turno";
            btnCancelarTurno.UseVisualStyleBackColor = true;
            btnCancelarTurno.Click += btnCancelarTurno_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnHoy);
            panel1.Controls.Add(lblFecha);
            panel1.Controls.Add(dtpFecha);
            panel1.Controls.Add(btnBuscar);
            panel1.Location = new Point(12, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(829, 60);
            panel1.TabIndex = 12;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiar.Location = new Point(1309, 16);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(1182, 16);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // FormAgendaMedica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(865, 380);
            Controls.Add(panel1);
            Controls.Add(btnCancelarTurno);
            Controls.Add(btnMarcarAusente);
            Controls.Add(btnMarcarAtendido);
            Controls.Add(btnVolver);
            Controls.Add(dgvTurnos);
            MaximizeBox = false;
            Name = "FormAgendaMedica";
            Text = "Agenda Médica";
            Load += FormAgendaMedica_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private DataGridView dgvTurnos;
        private Button btnHoy;
        private Button btnBuscar;
        private Button btnVolver;
        private Button btnMarcarAtendido;
        private Button btnMarcarAusente;
        private DataGridViewTextBoxColumn TurnoId;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnCancelarTurno;
        private Panel panel1;
        private Button btnLimpiar;
        private Button button1;
    }
}