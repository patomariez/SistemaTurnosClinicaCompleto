namespace Vista
{
    partial class FormHistoriaClinica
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
            groupBox1 = new GroupBox();
            lblDatosTurno = new Label();
            lblDatosPaciente = new Label();
            tabAtencion = new TabControl();
            tabHistorial = new TabPage();
            dgvDocumentosHistoricos = new DataGridView();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            btnDescargarDocumento = new Button();
            lblObservacionesHistorial = new Label();
            lblDiagnosticoHistorial = new Label();
            lblSintomasHistorial = new Label();
            rtbSintomasHistorial = new RichTextBox();
            rtbObservacionesHistorial = new RichTextBox();
            rtbDiagnosticoHistorial = new RichTextBox();
            dgvEvoluciones = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            tabEvolucion = new TabPage();
            lblObservacionesEvolucion = new Label();
            lblDiagnosticoEvolucion = new Label();
            lblSintomasEvolucion = new Label();
            rtbSintomasEvolucion = new RichTextBox();
            rtbObservacionesEvolucion = new RichTextBox();
            rtbDiagnosticoEvolucion = new RichTextBox();
            tabReceta = new TabPage();
            btnEliminar = new Button();
            dgvRecetas = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnAgregarReceta = new Button();
            lblFechaReceta = new Label();
            dtpFechaReceta = new DateTimePicker();
            lblNotaReceta = new Label();
            lblRp = new Label();
            rtbPrescripcion = new RichTextBox();
            tabCertificado = new TabPage();
            btnEliminarCertificado = new Button();
            dgvCertificados = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewCheckBoxColumn();
            chbIncluirDiagnostico = new CheckBox();
            numDiasReposo = new NumericUpDown();
            lblDiasReposo = new Label();
            btnAgregarCertificado = new Button();
            rtbCertificado = new RichTextBox();
            lblNotaCertificado = new Label();
            panel1 = new Panel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            groupBox1.SuspendLayout();
            tabAtencion.SuspendLayout();
            tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocumentosHistoricos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEvoluciones).BeginInit();
            tabEvolucion.SuspendLayout();
            tabReceta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecetas).BeginInit();
            tabCertificado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCertificados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiasReposo).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightBlue;
            groupBox1.Controls.Add(lblDatosTurno);
            groupBox1.Controls.Add(lblDatosPaciente);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1049, 112);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // lblDatosTurno
            // 
            lblDatosTurno.AutoSize = true;
            lblDatosTurno.Location = new Point(50, 70);
            lblDatosTurno.Name = "lblDatosTurno";
            lblDatosTurno.Size = new Size(108, 20);
            lblDatosTurno.TabIndex = 1;
            lblDatosTurno.Text = "DATOS TURNO";
            // 
            // lblDatosPaciente
            // 
            lblDatosPaciente.AutoSize = true;
            lblDatosPaciente.Location = new Point(50, 32);
            lblDatosPaciente.Name = "lblDatosPaciente";
            lblDatosPaciente.Size = new Size(124, 20);
            lblDatosPaciente.TabIndex = 0;
            lblDatosPaciente.Text = "DATOS PACIENTE";
            // 
            // tabAtencion
            // 
            tabAtencion.Controls.Add(tabHistorial);
            tabAtencion.Controls.Add(tabEvolucion);
            tabAtencion.Controls.Add(tabReceta);
            tabAtencion.Controls.Add(tabCertificado);
            tabAtencion.Location = new Point(12, 143);
            tabAtencion.Name = "tabAtencion";
            tabAtencion.SelectedIndex = 0;
            tabAtencion.Size = new Size(1049, 528);
            tabAtencion.TabIndex = 1;
            // 
            // tabHistorial
            // 
            tabHistorial.BackColor = Color.LightBlue;
            tabHistorial.Controls.Add(dgvDocumentosHistoricos);
            tabHistorial.Controls.Add(btnDescargarDocumento);
            tabHistorial.Controls.Add(lblObservacionesHistorial);
            tabHistorial.Controls.Add(lblDiagnosticoHistorial);
            tabHistorial.Controls.Add(lblSintomasHistorial);
            tabHistorial.Controls.Add(rtbSintomasHistorial);
            tabHistorial.Controls.Add(rtbObservacionesHistorial);
            tabHistorial.Controls.Add(rtbDiagnosticoHistorial);
            tabHistorial.Controls.Add(dgvEvoluciones);
            tabHistorial.Location = new Point(4, 29);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Padding = new Padding(3);
            tabHistorial.Size = new Size(1041, 495);
            tabHistorial.TabIndex = 0;
            tabHistorial.Text = "Historial Clínico";
            // 
            // dgvDocumentosHistoricos
            // 
            dgvDocumentosHistoricos.AllowUserToAddRows = false;
            dgvDocumentosHistoricos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDocumentosHistoricos.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn5 });
            dgvDocumentosHistoricos.Location = new Point(548, 322);
            dgvDocumentosHistoricos.Name = "dgvDocumentosHistoricos";
            dgvDocumentosHistoricos.ReadOnly = true;
            dgvDocumentosHistoricos.RowHeadersWidth = 51;
            dgvDocumentosHistoricos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDocumentosHistoricos.Size = new Size(467, 130);
            dgvDocumentosHistoricos.TabIndex = 32;
            dgvDocumentosHistoricos.CellFormatting += dgvDocumentosHistoricos_CellFormatting;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Tipo";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Detalle";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // btnDescargarDocumento
            // 
            btnDescargarDocumento.Location = new Point(685, 460);
            btnDescargarDocumento.Name = "btnDescargarDocumento";
            btnDescargarDocumento.Size = new Size(190, 29);
            btnDescargarDocumento.TabIndex = 31;
            btnDescargarDocumento.Text = "Descargar Documento";
            btnDescargarDocumento.UseVisualStyleBackColor = true;
            btnDescargarDocumento.Click += btnDescargarDocumento_Click;
            // 
            // lblObservacionesHistorial
            // 
            lblObservacionesHistorial.AutoSize = true;
            lblObservacionesHistorial.Location = new Point(548, 214);
            lblObservacionesHistorial.Name = "lblObservacionesHistorial";
            lblObservacionesHistorial.Size = new Size(207, 20);
            lblObservacionesHistorial.TabIndex = 29;
            lblObservacionesHistorial.Text = "Observaciones / plan a seguir:";
            // 
            // lblDiagnosticoHistorial
            // 
            lblDiagnosticoHistorial.AutoSize = true;
            lblDiagnosticoHistorial.Location = new Point(548, 117);
            lblDiagnosticoHistorial.Name = "lblDiagnosticoHistorial";
            lblDiagnosticoHistorial.Size = new Size(92, 20);
            lblDiagnosticoHistorial.TabIndex = 28;
            lblDiagnosticoHistorial.Text = "Diagnóstico:";
            // 
            // lblSintomasHistorial
            // 
            lblSintomasHistorial.AutoSize = true;
            lblSintomasHistorial.Location = new Point(548, 18);
            lblSintomasHistorial.Name = "lblSintomasHistorial";
            lblSintomasHistorial.Size = new Size(214, 20);
            lblSintomasHistorial.TabIndex = 24;
            lblSintomasHistorial.Text = "Síntomas / motivo de consulta:";
            // 
            // rtbSintomasHistorial
            // 
            rtbSintomasHistorial.BackColor = SystemColors.ControlLight;
            rtbSintomasHistorial.Location = new Point(548, 237);
            rtbSintomasHistorial.Name = "rtbSintomasHistorial";
            rtbSintomasHistorial.ReadOnly = true;
            rtbSintomasHistorial.Size = new Size(467, 61);
            rtbSintomasHistorial.TabIndex = 27;
            rtbSintomasHistorial.Text = "";
            // 
            // rtbObservacionesHistorial
            // 
            rtbObservacionesHistorial.BackColor = SystemColors.ControlLight;
            rtbObservacionesHistorial.Location = new Point(548, 140);
            rtbObservacionesHistorial.Name = "rtbObservacionesHistorial";
            rtbObservacionesHistorial.ReadOnly = true;
            rtbObservacionesHistorial.Size = new Size(467, 61);
            rtbObservacionesHistorial.TabIndex = 25;
            rtbObservacionesHistorial.Text = "";
            // 
            // rtbDiagnosticoHistorial
            // 
            rtbDiagnosticoHistorial.BackColor = SystemColors.ControlLight;
            rtbDiagnosticoHistorial.Location = new Point(548, 41);
            rtbDiagnosticoHistorial.Name = "rtbDiagnosticoHistorial";
            rtbDiagnosticoHistorial.ReadOnly = true;
            rtbDiagnosticoHistorial.Size = new Size(467, 61);
            rtbDiagnosticoHistorial.TabIndex = 26;
            rtbDiagnosticoHistorial.Text = "";
            // 
            // dgvEvoluciones
            // 
            dgvEvoluciones.AllowUserToAddRows = false;
            dgvEvoluciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvoluciones.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvEvoluciones.Location = new Point(26, 6);
            dgvEvoluciones.Name = "dgvEvoluciones";
            dgvEvoluciones.ReadOnly = true;
            dgvEvoluciones.RowHeadersWidth = 51;
            dgvEvoluciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvoluciones.Size = new Size(462, 481);
            dgvEvoluciones.TabIndex = 23;
            dgvEvoluciones.CellClick += dgvEvoluciones_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Fecha";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Especialidad";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Médico";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // tabEvolucion
            // 
            tabEvolucion.BackColor = Color.LightBlue;
            tabEvolucion.Controls.Add(lblObservacionesEvolucion);
            tabEvolucion.Controls.Add(lblDiagnosticoEvolucion);
            tabEvolucion.Controls.Add(lblSintomasEvolucion);
            tabEvolucion.Controls.Add(rtbSintomasEvolucion);
            tabEvolucion.Controls.Add(rtbObservacionesEvolucion);
            tabEvolucion.Controls.Add(rtbDiagnosticoEvolucion);
            tabEvolucion.Location = new Point(4, 29);
            tabEvolucion.Name = "tabEvolucion";
            tabEvolucion.Padding = new Padding(3);
            tabEvolucion.Size = new Size(1041, 495);
            tabEvolucion.TabIndex = 1;
            tabEvolucion.Text = "Evolución Actual";
            // 
            // lblObservacionesEvolucion
            // 
            lblObservacionesEvolucion.AutoSize = true;
            lblObservacionesEvolucion.Location = new Point(33, 342);
            lblObservacionesEvolucion.Name = "lblObservacionesEvolucion";
            lblObservacionesEvolucion.Size = new Size(207, 20);
            lblObservacionesEvolucion.TabIndex = 16;
            lblObservacionesEvolucion.Text = "Observaciones / plan a seguir:";
            // 
            // lblDiagnosticoEvolucion
            // 
            lblDiagnosticoEvolucion.AutoSize = true;
            lblDiagnosticoEvolucion.Location = new Point(33, 176);
            lblDiagnosticoEvolucion.Name = "lblDiagnosticoEvolucion";
            lblDiagnosticoEvolucion.Size = new Size(92, 20);
            lblDiagnosticoEvolucion.TabIndex = 15;
            lblDiagnosticoEvolucion.Text = "Diagnóstico:";
            // 
            // lblSintomasEvolucion
            // 
            lblSintomasEvolucion.AutoSize = true;
            lblSintomasEvolucion.Location = new Point(33, 21);
            lblSintomasEvolucion.Name = "lblSintomasEvolucion";
            lblSintomasEvolucion.Size = new Size(214, 20);
            lblSintomasEvolucion.TabIndex = 11;
            lblSintomasEvolucion.Text = "Síntomas / motivo de consulta:";
            // 
            // rtbSintomasEvolucion
            // 
            rtbSintomasEvolucion.Location = new Point(33, 58);
            rtbSintomasEvolucion.Name = "rtbSintomasEvolucion";
            rtbSintomasEvolucion.Size = new Size(975, 84);
            rtbSintomasEvolucion.TabIndex = 14;
            rtbSintomasEvolucion.Text = "";
            // 
            // rtbObservacionesEvolucion
            // 
            rtbObservacionesEvolucion.Location = new Point(33, 388);
            rtbObservacionesEvolucion.Name = "rtbObservacionesEvolucion";
            rtbObservacionesEvolucion.Size = new Size(975, 84);
            rtbObservacionesEvolucion.TabIndex = 12;
            rtbObservacionesEvolucion.Text = "";
            // 
            // rtbDiagnosticoEvolucion
            // 
            rtbDiagnosticoEvolucion.Location = new Point(33, 221);
            rtbDiagnosticoEvolucion.Name = "rtbDiagnosticoEvolucion";
            rtbDiagnosticoEvolucion.Size = new Size(975, 84);
            rtbDiagnosticoEvolucion.TabIndex = 13;
            rtbDiagnosticoEvolucion.Text = "";
            // 
            // tabReceta
            // 
            tabReceta.BackColor = Color.LightBlue;
            tabReceta.Controls.Add(btnEliminar);
            tabReceta.Controls.Add(dgvRecetas);
            tabReceta.Controls.Add(btnAgregarReceta);
            tabReceta.Controls.Add(lblFechaReceta);
            tabReceta.Controls.Add(dtpFechaReceta);
            tabReceta.Controls.Add(lblNotaReceta);
            tabReceta.Controls.Add(lblRp);
            tabReceta.Controls.Add(rtbPrescripcion);
            tabReceta.Location = new Point(4, 29);
            tabReceta.Name = "tabReceta";
            tabReceta.Padding = new Padding(3);
            tabReceta.Size = new Size(1041, 495);
            tabReceta.TabIndex = 2;
            tabReceta.Text = "Receta Digital";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(158, 429);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(142, 29);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar Receta";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvRecetas
            // 
            dgvRecetas.AllowUserToAddRows = false;
            dgvRecetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecetas.Columns.AddRange(new DataGridViewColumn[] { Column4, Column5 });
            dgvRecetas.Location = new Point(6, 206);
            dgvRecetas.Name = "dgvRecetas";
            dgvRecetas.ReadOnly = true;
            dgvRecetas.RowHeadersWidth = 51;
            dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecetas.Size = new Size(457, 205);
            dgvRecetas.TabIndex = 6;
            dgvRecetas.CellClick += dgvRecetas_CellClick;
            // 
            // Column4
            // 
            Column4.HeaderText = "Fecha";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Detalle";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // btnAgregarReceta
            // 
            btnAgregarReceta.Location = new Point(119, 93);
            btnAgregarReceta.Name = "btnAgregarReceta";
            btnAgregarReceta.Size = new Size(181, 64);
            btnAgregarReceta.TabIndex = 3;
            btnAgregarReceta.Text = "Agregar Receta";
            btnAgregarReceta.UseVisualStyleBackColor = true;
            btnAgregarReceta.Click += btnAgregarReceta_Click;
            // 
            // lblFechaReceta
            // 
            lblFechaReceta.AutoSize = true;
            lblFechaReceta.Location = new Point(30, 24);
            lblFechaReceta.Name = "lblFechaReceta";
            lblFechaReceta.Size = new Size(50, 20);
            lblFechaReceta.TabIndex = 5;
            lblFechaReceta.Text = "Fecha:";
            // 
            // dtpFechaReceta
            // 
            dtpFechaReceta.Location = new Point(97, 24);
            dtpFechaReceta.Name = "dtpFechaReceta";
            dtpFechaReceta.Size = new Size(286, 27);
            dtpFechaReceta.TabIndex = 4;
            // 
            // lblNotaReceta
            // 
            lblNotaReceta.AutoSize = true;
            lblNotaReceta.Location = new Point(383, 472);
            lblNotaReceta.Name = "lblNotaReceta";
            lblNotaReceta.Size = new Size(655, 20);
            lblNotaReceta.TabIndex = 3;
            lblNotaReceta.Text = "Nota: Al finalizar la atención, esta receta se exportará automáticamente como un documento PDF";
            // 
            // lblRp
            // 
            lblRp.AutoSize = true;
            lblRp.Location = new Point(433, 9);
            lblRp.Name = "lblRp";
            lblRp.Size = new Size(33, 20);
            lblRp.TabIndex = 1;
            lblRp.Text = "Rp/";
            // 
            // rtbPrescripcion
            // 
            rtbPrescripcion.Location = new Point(472, 6);
            rtbPrescripcion.Name = "rtbPrescripcion";
            rtbPrescripcion.Size = new Size(569, 405);
            rtbPrescripcion.TabIndex = 0;
            rtbPrescripcion.Text = "";
            // 
            // tabCertificado
            // 
            tabCertificado.BackColor = Color.LightBlue;
            tabCertificado.Controls.Add(btnEliminarCertificado);
            tabCertificado.Controls.Add(dgvCertificados);
            tabCertificado.Controls.Add(chbIncluirDiagnostico);
            tabCertificado.Controls.Add(numDiasReposo);
            tabCertificado.Controls.Add(lblDiasReposo);
            tabCertificado.Controls.Add(btnAgregarCertificado);
            tabCertificado.Controls.Add(rtbCertificado);
            tabCertificado.Controls.Add(lblNotaCertificado);
            tabCertificado.Location = new Point(4, 29);
            tabCertificado.Name = "tabCertificado";
            tabCertificado.Padding = new Padding(3);
            tabCertificado.Size = new Size(1041, 495);
            tabCertificado.TabIndex = 3;
            tabCertificado.Text = "Certificado Médico";
            // 
            // btnEliminarCertificado
            // 
            btnEliminarCertificado.Location = new Point(153, 443);
            btnEliminarCertificado.Name = "btnEliminarCertificado";
            btnEliminarCertificado.Size = new Size(156, 29);
            btnEliminarCertificado.TabIndex = 11;
            btnEliminarCertificado.Text = "Eliminar Certificado";
            btnEliminarCertificado.UseVisualStyleBackColor = true;
            btnEliminarCertificado.Click += btnEliminarCertificado_Click;
            // 
            // dgvCertificados
            // 
            dgvCertificados.AllowUserToAddRows = false;
            dgvCertificados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCertificados.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, Column6 });
            dgvCertificados.Location = new Point(15, 220);
            dgvCertificados.Name = "dgvCertificados";
            dgvCertificados.ReadOnly = true;
            dgvCertificados.RowHeadersWidth = 51;
            dgvCertificados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCertificados.Size = new Size(445, 205);
            dgvCertificados.TabIndex = 10;
            dgvCertificados.CellClick += dgvCertificados_CellClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Fecha";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Días Reposo";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Diagnóstico Incluido";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 125;
            // 
            // chbIncluirDiagnostico
            // 
            chbIncluirDiagnostico.AutoSize = true;
            chbIncluirDiagnostico.Location = new Point(45, 100);
            chbIncluirDiagnostico.Name = "chbIncluirDiagnostico";
            chbIncluirDiagnostico.Size = new Size(264, 24);
            chbIncluirDiagnostico.TabIndex = 9;
            chbIncluirDiagnostico.Text = "Incluir diagnóstico en el certificado";
            chbIncluirDiagnostico.UseVisualStyleBackColor = true;
            // 
            // numDiasReposo
            // 
            numDiasReposo.Location = new Point(182, 46);
            numDiasReposo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDiasReposo.Name = "numDiasReposo";
            numDiasReposo.Size = new Size(46, 27);
            numDiasReposo.TabIndex = 8;
            numDiasReposo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDiasReposo
            // 
            lblDiasReposo.AutoSize = true;
            lblDiasReposo.Location = new Point(50, 48);
            lblDiasReposo.Name = "lblDiasReposo";
            lblDiasReposo.Size = new Size(112, 20);
            lblDiasReposo.TabIndex = 7;
            lblDiasReposo.Text = "Días de reposo:";
            // 
            // btnAgregarCertificado
            // 
            btnAgregarCertificado.Location = new Point(153, 157);
            btnAgregarCertificado.Name = "btnAgregarCertificado";
            btnAgregarCertificado.Size = new Size(156, 37);
            btnAgregarCertificado.TabIndex = 6;
            btnAgregarCertificado.Text = "Agregar Certificado";
            btnAgregarCertificado.UseVisualStyleBackColor = true;
            btnAgregarCertificado.Click += btnAgregarCertificado_Click;
            // 
            // rtbCertificado
            // 
            rtbCertificado.Location = new Point(496, 26);
            rtbCertificado.Name = "rtbCertificado";
            rtbCertificado.Size = new Size(525, 405);
            rtbCertificado.TabIndex = 5;
            rtbCertificado.Text = "";
            // 
            // lblNotaCertificado
            // 
            lblNotaCertificado.AutoSize = true;
            lblNotaCertificado.Location = new Point(350, 472);
            lblNotaCertificado.Name = "lblNotaCertificado";
            lblNotaCertificado.Size = new Size(685, 20);
            lblNotaCertificado.TabIndex = 4;
            lblNotaCertificado.Text = "Nota: Al finalizar la atención, este certificado se exportará automáticamente como un documento PDF";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(btnCancelar);
            panel1.Location = new Point(258, 694);
            panel1.Name = "panel1";
            panel1.Size = new Size(573, 79);
            panel1.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(65, 18);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(249, 39);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Finalizar Atención y Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(399, 18);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 39);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormHistoriaClinica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1073, 790);
            Controls.Add(panel1);
            Controls.Add(tabAtencion);
            Controls.Add(groupBox1);
            Name = "FormHistoriaClinica";
            Text = "Historia Clínica";
            Load += FormHistoriaClinica_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabAtencion.ResumeLayout(false);
            tabHistorial.ResumeLayout(false);
            tabHistorial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocumentosHistoricos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEvoluciones).EndInit();
            tabEvolucion.ResumeLayout(false);
            tabEvolucion.PerformLayout();
            tabReceta.ResumeLayout(false);
            tabReceta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecetas).EndInit();
            tabCertificado.ResumeLayout(false);
            tabCertificado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCertificados).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiasReposo).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblDatosTurno;
        private Label lblDatosPaciente;
        private TabControl tabAtencion;
        private TabPage tabHistorial;
        private TabPage tabEvolucion;
        private TabPage tabReceta;
        private Panel panel1;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblObservacionesEvolucion;
        private Label lblDiagnosticoEvolucion;
        private Label lblSintomasEvolucion;
        private RichTextBox rtbSintomasEvolucion;
        private RichTextBox rtbObservacionesEvolucion;
        private RichTextBox rtbDiagnosticoEvolucion;
        private Label lblObservacionesHistorial;
        private Label lblDiagnosticoHistorial;
        private Label lblSintomasHistorial;
        private RichTextBox rtbSintomasHistorial;
        private RichTextBox rtbObservacionesHistorial;
        private RichTextBox rtbDiagnosticoHistorial;
        private DataGridView dgvEvoluciones;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Label lblRp;
        private RichTextBox rtbPrescripcion;
        private Label lblNotaReceta;
        private DataGridView dgvRecetas;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Button btnAgregarReceta;
        private Label lblFechaReceta;
        private DateTimePicker dtpFechaReceta;
        private Button btnEliminar;
        private TabPage tabCertificado;
        private Label lblNotaCertificado;
        private RichTextBox rtbCertificado;
        private CheckBox chbIncluirDiagnostico;
        private NumericUpDown numDiasReposo;
        private Label lblDiasReposo;
        private Button btnAgregarCertificado;
        private Button btnEliminarCertificado;
        private DataGridView dgvCertificados;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewCheckBoxColumn Column6;
        private DataGridView dgvDocumentosHistoricos;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private Button btnDescargarDocumento;
    }
}