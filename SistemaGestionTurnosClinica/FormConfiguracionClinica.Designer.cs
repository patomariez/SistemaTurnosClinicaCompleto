namespace Vista
{
    partial class FormConfiguracionClinica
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
            lblDiasHorizonte = new Label();
            lblHorasRecordatorio = new Label();
            lblHorasAntConfirmacion = new Label();
            lblTelefono = new Label();
            lblDireccion = new Label();
            lblNombre = new Label();
            lblDatosClinica = new Label();
            txtNombreClinica = new TextBox();
            txtTelefonoClinica = new TextBox();
            txtDireccionClinica = new TextBox();
            numToleranciaAusencia = new NumericUpDown();
            numIntervaloTimer = new NumericUpDown();
            numHorasConfirmacion = new NumericUpDown();
            numDiasHorizonte = new NumericUpDown();
            numHorasRecordatorio = new NumericUpDown();
            lblToleranciaAusencia = new Label();
            lblIntervaloTimer = new Label();
            chkCancelarNoConfirmados = new CheckBox();
            btnGuardar = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)numToleranciaAusencia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIntervaloTimer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHorasConfirmacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiasHorizonte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHorasRecordatorio).BeginInit();
            SuspendLayout();
            // 
            // lblDiasHorizonte
            // 
            lblDiasHorizonte.AutoSize = true;
            lblDiasHorizonte.Location = new Point(134, 315);
            lblDiasHorizonte.Name = "lblDiasHorizonte";
            lblDiasHorizonte.Size = new Size(263, 20);
            lblDiasHorizonte.TabIndex = 1;
            lblDiasHorizonte.Text = "Días antelación para reservar un turno:";
            // 
            // lblHorasRecordatorio
            // 
            lblHorasRecordatorio.AutoSize = true;
            lblHorasRecordatorio.Location = new Point(12, 268);
            lblHorasRecordatorio.Name = "lblHorasRecordatorio";
            lblHorasRecordatorio.Size = new Size(385, 20);
            lblHorasRecordatorio.TabIndex = 2;
            lblHorasRecordatorio.Text = "Tiempo de envío de recordatorio antes del turno (horas):";
            // 
            // lblHorasAntConfirmacion
            // 
            lblHorasAntConfirmacion.AutoSize = true;
            lblHorasAntConfirmacion.Location = new Point(37, 221);
            lblHorasAntConfirmacion.Name = "lblHorasAntConfirmacion";
            lblHorasAntConfirmacion.Size = new Size(360, 20);
            lblHorasAntConfirmacion.TabIndex = 3;
            lblHorasAntConfirmacion.Text = "Tiempo límite para confirmar antes del turno (horas):";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(497, 56);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(259, 56);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 5;
            lblDireccion.Text = "Dirección:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre:";
            // 
            // lblDatosClinica
            // 
            lblDatosClinica.AutoSize = true;
            lblDatosClinica.Location = new Point(9, 20);
            lblDatosClinica.Name = "lblDatosClinica";
            lblDatosClinica.Size = new Size(116, 20);
            lblDatosClinica.TabIndex = 7;
            lblDatosClinica.Text = "DATOS CLÍNICA:";
            // 
            // txtNombreClinica
            // 
            txtNombreClinica.Location = new Point(9, 79);
            txtNombreClinica.Name = "txtNombreClinica";
            txtNombreClinica.Size = new Size(211, 27);
            txtNombreClinica.TabIndex = 8;
            // 
            // txtTelefonoClinica
            // 
            txtTelefonoClinica.Location = new Point(497, 79);
            txtTelefonoClinica.Name = "txtTelefonoClinica";
            txtTelefonoClinica.Size = new Size(211, 27);
            txtTelefonoClinica.TabIndex = 9;
            // 
            // txtDireccionClinica
            // 
            txtDireccionClinica.Location = new Point(259, 79);
            txtDireccionClinica.Name = "txtDireccionClinica";
            txtDireccionClinica.Size = new Size(211, 27);
            txtDireccionClinica.TabIndex = 10;
            // 
            // numToleranciaAusencia
            // 
            numToleranciaAusencia.Location = new Point(403, 388);
            numToleranciaAusencia.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numToleranciaAusencia.Name = "numToleranciaAusencia";
            numToleranciaAusencia.Size = new Size(61, 27);
            numToleranciaAusencia.TabIndex = 11;
            // 
            // numIntervaloTimer
            // 
            numIntervaloTimer.Location = new Point(403, 435);
            numIntervaloTimer.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numIntervaloTimer.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numIntervaloTimer.Name = "numIntervaloTimer";
            numIntervaloTimer.Size = new Size(61, 27);
            numIntervaloTimer.TabIndex = 13;
            numIntervaloTimer.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numHorasConfirmacion
            // 
            numHorasConfirmacion.Location = new Point(403, 219);
            numHorasConfirmacion.Maximum = new decimal(new int[] { 168, 0, 0, 0 });
            numHorasConfirmacion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHorasConfirmacion.Name = "numHorasConfirmacion";
            numHorasConfirmacion.Size = new Size(61, 27);
            numHorasConfirmacion.TabIndex = 14;
            numHorasConfirmacion.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numDiasHorizonte
            // 
            numDiasHorizonte.Location = new Point(403, 313);
            numDiasHorizonte.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numDiasHorizonte.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDiasHorizonte.Name = "numDiasHorizonte";
            numDiasHorizonte.Size = new Size(61, 27);
            numDiasHorizonte.TabIndex = 15;
            numDiasHorizonte.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numHorasRecordatorio
            // 
            numHorasRecordatorio.Location = new Point(403, 266);
            numHorasRecordatorio.Maximum = new decimal(new int[] { 336, 0, 0, 0 });
            numHorasRecordatorio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHorasRecordatorio.Name = "numHorasRecordatorio";
            numHorasRecordatorio.Size = new Size(61, 27);
            numHorasRecordatorio.TabIndex = 16;
            numHorasRecordatorio.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblToleranciaAusencia
            // 
            lblToleranciaAusencia.AutoSize = true;
            lblToleranciaAusencia.Location = new Point(34, 388);
            lblToleranciaAusencia.Name = "lblToleranciaAusencia";
            lblToleranciaAusencia.Size = new Size(363, 20);
            lblToleranciaAusencia.TabIndex = 17;
            lblToleranciaAusencia.Text = "Minutos de tolerancia antes de marcar como ausente:";
            // 
            // lblIntervaloTimer
            // 
            lblIntervaloTimer.AutoSize = true;
            lblIntervaloTimer.Location = new Point(33, 435);
            lblIntervaloTimer.Name = "lblIntervaloTimer";
            lblIntervaloTimer.Size = new Size(364, 20);
            lblIntervaloTimer.TabIndex = 18;
            lblIntervaloTimer.Text = "Intervalo de timer para cancelación automática (min):";
            // 
            // chkCancelarNoConfirmados
            // 
            chkCancelarNoConfirmados.AutoSize = true;
            chkCancelarNoConfirmados.Location = new Point(134, 148);
            chkCancelarNoConfirmados.Name = "chkCancelarNoConfirmados";
            chkCancelarNoConfirmados.Size = new Size(438, 24);
            chkCancelarNoConfirmados.TabIndex = 19;
            chkCancelarNoConfirmados.Text = "Cancelar automáticamente turnos no confirmados en término";
            chkCancelarNoConfirmados.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(134, 498);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 37);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(437, 498);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(135, 37);
            btnVolver.TabIndex = 21;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormConfiguracionClinica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 546);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(chkCancelarNoConfirmados);
            Controls.Add(lblIntervaloTimer);
            Controls.Add(lblToleranciaAusencia);
            Controls.Add(numHorasRecordatorio);
            Controls.Add(numDiasHorizonte);
            Controls.Add(numHorasConfirmacion);
            Controls.Add(numIntervaloTimer);
            Controls.Add(numToleranciaAusencia);
            Controls.Add(txtDireccionClinica);
            Controls.Add(txtTelefonoClinica);
            Controls.Add(txtNombreClinica);
            Controls.Add(lblDatosClinica);
            Controls.Add(lblNombre);
            Controls.Add(lblDireccion);
            Controls.Add(lblTelefono);
            Controls.Add(lblHorasAntConfirmacion);
            Controls.Add(lblHorasRecordatorio);
            Controls.Add(lblDiasHorizonte);
            Name = "FormConfiguracionClinica";
            Text = "Configuración Clínica";
            Load += FormConfiguracionClinica_Load;
            ((System.ComponentModel.ISupportInitialize)numToleranciaAusencia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIntervaloTimer).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHorasConfirmacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiasHorizonte).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHorasRecordatorio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblDiasHorizonte;
        private Label lblHorasRecordatorio;
        private Label lblHorasAntConfirmacion;
        private Label lblTelefono;
        private Label lblDireccion;
        private Label lblNombre;
        private Label lblDatosClinica;
        private TextBox txtNombreClinica;
        private TextBox txtTelefonoClinica;
        private TextBox txtDireccionClinica;
        private NumericUpDown numToleranciaAusencia;
        private NumericUpDown numIntervaloTimer;
        private NumericUpDown numHorasConfirmacion;
        private NumericUpDown numDiasHorizonte;
        private NumericUpDown numHorasRecordatorio;
        private Label lblToleranciaAusencia;
        private Label lblIntervaloTimer;
        private CheckBox chkCancelarNoConfirmados;
        private Button btnGuardar;
        private Button btnVolver;
    }
}