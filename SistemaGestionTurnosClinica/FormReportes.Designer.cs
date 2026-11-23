namespace SistemaGestionTurnosClinica
{
    partial class FormReportes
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel7 = new Panel();
            cmbMedicoMed = new ComboBox();
            lblMedicoMed = new Label();
            lblEspecialidadMed = new Label();
            cmbEspecialidadMed = new ComboBox();
            btnExportarPDFMed = new Button();
            lblDesdeMed = new Label();
            btnConsultarMed = new Button();
            lblHastaMed = new Label();
            dtpFechaDesdeMed = new DateTimePicker();
            dtpFechaHastaMed = new DateTimePicker();
            panel3 = new Panel();
            lblKpiAusentismoMedicos = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvReporteMedicos = new DataGridView();
            chartMedicos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel2 = new Panel();
            lblKpiEfectividadMedicos = new Label();
            panel1 = new Panel();
            lblKpiTotalMedicos = new Label();
            tabPage2 = new TabPage();
            lblEspecialidad = new Label();
            cmbEspecialidadFranja = new ComboBox();
            lblDesdeFranja = new Label();
            dtpFechaDesdeFranja = new DateTimePicker();
            lblHastaFranja = new Label();
            dtpFechaHastaFranja = new DateTimePicker();
            chartFranja = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvReporteFranja = new DataGridView();
            panel4 = new Panel();
            lblKpiAusentismoFranja = new Label();
            panel5 = new Panel();
            lblKpiEfectividadFranja = new Label();
            panel6 = new Panel();
            lblKpiTotalFranja = new Label();
            btnExportarPDFFranja = new Button();
            btnConsultarFranja = new Button();
            btnVolver = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporteMedicos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartMedicos).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFranja).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteFranja).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1453, 661);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel7);
            tabPage1.Controls.Add(panel3);
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1445, 628);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Reporte por Médico";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(cmbMedicoMed);
            panel7.Controls.Add(lblMedicoMed);
            panel7.Controls.Add(lblEspecialidadMed);
            panel7.Controls.Add(cmbEspecialidadMed);
            panel7.Controls.Add(btnExportarPDFMed);
            panel7.Controls.Add(lblDesdeMed);
            panel7.Controls.Add(btnConsultarMed);
            panel7.Controls.Add(lblHastaMed);
            panel7.Controls.Add(dtpFechaDesdeMed);
            panel7.Controls.Add(dtpFechaHastaMed);
            panel7.Location = new Point(381, 22);
            panel7.Name = "panel7";
            panel7.Size = new Size(731, 201);
            panel7.TabIndex = 2;
            // 
            // cmbMedicoMed
            // 
            cmbMedicoMed.Anchor = AnchorStyles.Top;
            cmbMedicoMed.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicoMed.FormattingEnabled = true;
            cmbMedicoMed.Location = new Point(141, 64);
            cmbMedicoMed.Name = "cmbMedicoMed";
            cmbMedicoMed.Size = new Size(177, 28);
            cmbMedicoMed.TabIndex = 4;
            // 
            // lblMedicoMed
            // 
            lblMedicoMed.Anchor = AnchorStyles.Top;
            lblMedicoMed.AutoSize = true;
            lblMedicoMed.Location = new Point(68, 72);
            lblMedicoMed.Name = "lblMedicoMed";
            lblMedicoMed.Size = new Size(62, 20);
            lblMedicoMed.TabIndex = 1;
            lblMedicoMed.Text = "Médico:";
            // 
            // lblEspecialidadMed
            // 
            lblEspecialidadMed.Anchor = AnchorStyles.Top;
            lblEspecialidadMed.AutoSize = true;
            lblEspecialidadMed.Location = new Point(34, 33);
            lblEspecialidadMed.Name = "lblEspecialidadMed";
            lblEspecialidadMed.Size = new Size(96, 20);
            lblEspecialidadMed.TabIndex = 10;
            lblEspecialidadMed.Text = "Especialidad:";
            // 
            // cmbEspecialidadMed
            // 
            cmbEspecialidadMed.Anchor = AnchorStyles.Top;
            cmbEspecialidadMed.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidadMed.FormattingEnabled = true;
            cmbEspecialidadMed.Location = new Point(141, 25);
            cmbEspecialidadMed.Name = "cmbEspecialidadMed";
            cmbEspecialidadMed.Size = new Size(177, 28);
            cmbEspecialidadMed.TabIndex = 11;
            cmbEspecialidadMed.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // btnExportarPDFMed
            // 
            btnExportarPDFMed.Anchor = AnchorStyles.Top;
            btnExportarPDFMed.Enabled = false;
            btnExportarPDFMed.Location = new Point(373, 148);
            btnExportarPDFMed.Name = "btnExportarPDFMed";
            btnExportarPDFMed.Size = new Size(149, 35);
            btnExportarPDFMed.TabIndex = 12;
            btnExportarPDFMed.Text = "Exportar PDF";
            btnExportarPDFMed.UseVisualStyleBackColor = true;
            btnExportarPDFMed.Click += btnExportarPDF_Click;
            // 
            // lblDesdeMed
            // 
            lblDesdeMed.Anchor = AnchorStyles.Top;
            lblDesdeMed.AutoSize = true;
            lblDesdeMed.Location = new Point(361, 33);
            lblDesdeMed.Name = "lblDesdeMed";
            lblDesdeMed.Size = new Size(54, 20);
            lblDesdeMed.TabIndex = 2;
            lblDesdeMed.Text = "Desde:";
            // 
            // btnConsultarMed
            // 
            btnConsultarMed.Anchor = AnchorStyles.Top;
            btnConsultarMed.Location = new Point(195, 148);
            btnConsultarMed.Name = "btnConsultarMed";
            btnConsultarMed.Size = new Size(149, 35);
            btnConsultarMed.TabIndex = 7;
            btnConsultarMed.Text = "Consultar";
            btnConsultarMed.UseVisualStyleBackColor = true;
            btnConsultarMed.Click += btnConsultar_Click;
            // 
            // lblHastaMed
            // 
            lblHastaMed.Anchor = AnchorStyles.Top;
            lblHastaMed.AutoSize = true;
            lblHastaMed.Location = new Point(365, 81);
            lblHastaMed.Name = "lblHastaMed";
            lblHastaMed.Size = new Size(50, 20);
            lblHastaMed.TabIndex = 3;
            lblHastaMed.Text = "Hasta:";
            // 
            // dtpFechaDesdeMed
            // 
            dtpFechaDesdeMed.Anchor = AnchorStyles.Top;
            dtpFechaDesdeMed.Location = new Point(426, 28);
            dtpFechaDesdeMed.Name = "dtpFechaDesdeMed";
            dtpFechaDesdeMed.Size = new Size(274, 27);
            dtpFechaDesdeMed.TabIndex = 5;
            // 
            // dtpFechaHastaMed
            // 
            dtpFechaHastaMed.Anchor = AnchorStyles.Top;
            dtpFechaHastaMed.Location = new Point(426, 76);
            dtpFechaHastaMed.Name = "dtpFechaHastaMed";
            dtpFechaHastaMed.Size = new Size(274, 27);
            dtpFechaHastaMed.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblKpiAusentismoMedicos);
            panel3.ForeColor = Color.FromArgb(0, 48, 73);
            panel3.Location = new Point(1126, 248);
            panel3.Name = "panel3";
            panel3.Size = new Size(185, 39);
            panel3.TabIndex = 14;
            // 
            // lblKpiAusentismoMedicos
            // 
            lblKpiAusentismoMedicos.AutoSize = true;
            lblKpiAusentismoMedicos.Location = new Point(41, 10);
            lblKpiAusentismoMedicos.Name = "lblKpiAusentismoMedicos";
            lblKpiAusentismoMedicos.Size = new Size(50, 20);
            lblKpiAusentismoMedicos.TabIndex = 16;
            lblKpiAusentismoMedicos.Text = "label3";
            lblKpiAusentismoMedicos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54.2386436F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.7613564F));
            tableLayoutPanel1.Controls.Add(dgvReporteMedicos, 0, 0);
            tableLayoutPanel1.Controls.Add(chartMedicos, 1, 0);
            tableLayoutPanel1.Location = new Point(6, 305);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1433, 317);
            tableLayoutPanel1.TabIndex = 17;
            // 
            // dgvReporteMedicos
            // 
            dgvReporteMedicos.AllowUserToAddRows = false;
            dgvReporteMedicos.AllowUserToDeleteRows = false;
            dgvReporteMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvReporteMedicos.BackgroundColor = Color.White;
            dgvReporteMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporteMedicos.Dock = DockStyle.Fill;
            dgvReporteMedicos.Location = new Point(3, 3);
            dgvReporteMedicos.Name = "dgvReporteMedicos";
            dgvReporteMedicos.ReadOnly = true;
            dgvReporteMedicos.RowHeadersVisible = false;
            dgvReporteMedicos.RowHeadersWidth = 51;
            dgvReporteMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporteMedicos.Size = new Size(771, 311);
            dgvReporteMedicos.TabIndex = 15;
            // 
            // chartMedicos
            // 
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.Angle = -25;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartArea1.Name = "ChartArea1";
            chartMedicos.ChartAreas.Add(chartArea1);
            chartMedicos.Dock = DockStyle.Fill;
            legend1.Alignment = StringAlignment.Center;
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            chartMedicos.Legends.Add(legend1);
            chartMedicos.Location = new Point(780, 3);
            chartMedicos.Name = "chartMedicos";
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.FromArgb(0, 123, 255);
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Atendidos";
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.FromArgb(220, 53, 69);
            series2.IsValueShownAsLabel = true;
            series2.Legend = "Legend1";
            series2.Name = "Ausentes";
            series3.ChartArea = "ChartArea1";
            series3.Color = Color.FromArgb(108, 117, 125);
            series3.IsValueShownAsLabel = true;
            series3.Legend = "Legend1";
            series3.Name = "Cancelados";
            series4.ChartArea = "ChartArea1";
            series4.Color = Color.FromArgb(255, 193, 7);
            series4.IsValueShownAsLabel = true;
            series4.Legend = "Legend1";
            series4.Name = "Pendientes";
            chartMedicos.Series.Add(series1);
            chartMedicos.Series.Add(series2);
            chartMedicos.Series.Add(series3);
            chartMedicos.Series.Add(series4);
            chartMedicos.Size = new Size(650, 311);
            chartMedicos.TabIndex = 1;
            chartMedicos.Text = "chart1";
            title1.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title1.ForeColor = Color.FromArgb(0, 48, 73);
            title1.Name = "Title1";
            title1.Text = "Distribución de Turnos por Médico";
            chartMedicos.Titles.Add(title1);
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblKpiEfectividadMedicos);
            panel2.ForeColor = Color.FromArgb(0, 48, 73);
            panel2.Location = new Point(653, 248);
            panel2.Name = "panel2";
            panel2.Size = new Size(185, 39);
            panel2.TabIndex = 13;
            // 
            // lblKpiEfectividadMedicos
            // 
            lblKpiEfectividadMedicos.AutoSize = true;
            lblKpiEfectividadMedicos.Location = new Point(3, 10);
            lblKpiEfectividadMedicos.Name = "lblKpiEfectividadMedicos";
            lblKpiEfectividadMedicos.Size = new Size(178, 20);
            lblKpiEfectividadMedicos.TabIndex = 16;
            lblKpiEfectividadMedicos.Text = "lblKpiEfectividadMedicos";
            lblKpiEfectividadMedicos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblKpiTotalMedicos);
            panel1.ForeColor = Color.FromArgb(0, 48, 73);
            panel1.Location = new Point(99, 248);
            panel1.Name = "panel1";
            panel1.Size = new Size(161, 39);
            panel1.TabIndex = 1;
            // 
            // lblKpiTotalMedicos
            // 
            lblKpiTotalMedicos.AutoSize = true;
            lblKpiTotalMedicos.Location = new Point(12, 10);
            lblKpiTotalMedicos.Name = "lblKpiTotalMedicos";
            lblKpiTotalMedicos.Size = new Size(137, 20);
            lblKpiTotalMedicos.TabIndex = 1;
            lblKpiTotalMedicos.Text = "lblKpiTotalMedicos";
            lblKpiTotalMedicos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblEspecialidad);
            tabPage2.Controls.Add(cmbEspecialidadFranja);
            tabPage2.Controls.Add(lblDesdeFranja);
            tabPage2.Controls.Add(dtpFechaDesdeFranja);
            tabPage2.Controls.Add(lblHastaFranja);
            tabPage2.Controls.Add(dtpFechaHastaFranja);
            tabPage2.Controls.Add(chartFranja);
            tabPage2.Controls.Add(dgvReporteFranja);
            tabPage2.Controls.Add(panel4);
            tabPage2.Controls.Add(panel5);
            tabPage2.Controls.Add(panel6);
            tabPage2.Controls.Add(btnExportarPDFFranja);
            tabPage2.Controls.Add(btnConsultarFranja);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1445, 628);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Reporte por Franja Horaria";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(793, 71);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 33;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // cmbEspecialidadFranja
            // 
            cmbEspecialidadFranja.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidadFranja.FormattingEnabled = true;
            cmbEspecialidadFranja.Location = new Point(895, 71);
            cmbEspecialidadFranja.Name = "cmbEspecialidadFranja";
            cmbEspecialidadFranja.Size = new Size(155, 28);
            cmbEspecialidadFranja.TabIndex = 17;
            // 
            // lblDesdeFranja
            // 
            lblDesdeFranja.AutoSize = true;
            lblDesdeFranja.Location = new Point(331, 59);
            lblDesdeFranja.Name = "lblDesdeFranja";
            lblDesdeFranja.Size = new Size(54, 20);
            lblDesdeFranja.TabIndex = 32;
            lblDesdeFranja.Text = "Desde:";
            // 
            // dtpFechaDesdeFranja
            // 
            dtpFechaDesdeFranja.Location = new Point(387, 54);
            dtpFechaDesdeFranja.Name = "dtpFechaDesdeFranja";
            dtpFechaDesdeFranja.Size = new Size(274, 27);
            dtpFechaDesdeFranja.TabIndex = 17;
            // 
            // lblHastaFranja
            // 
            lblHastaFranja.AutoSize = true;
            lblHastaFranja.Location = new Point(331, 101);
            lblHastaFranja.Name = "lblHastaFranja";
            lblHastaFranja.Size = new Size(50, 20);
            lblHastaFranja.TabIndex = 31;
            lblHastaFranja.Text = "Hasta:";
            // 
            // dtpFechaHastaFranja
            // 
            dtpFechaHastaFranja.Location = new Point(387, 96);
            dtpFechaHastaFranja.Name = "dtpFechaHastaFranja";
            dtpFechaHastaFranja.Size = new Size(274, 27);
            dtpFechaHastaFranja.TabIndex = 17;
            // 
            // chartFranja
            // 
            chartArea2.AxisX.Interval = 1D;
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.LabelStyle.Angle = -25;
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartArea2.Name = "ChartArea1";
            chartFranja.ChartAreas.Add(chartArea2);
            legend2.Alignment = StringAlignment.Center;
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend2.Name = "Legend1";
            chartFranja.Legends.Add(legend2);
            chartFranja.Location = new Point(895, 309);
            chartFranja.Name = "chartFranja";
            series5.ChartArea = "ChartArea1";
            series5.Color = Color.FromArgb(0, 123, 255);
            series5.IsValueShownAsLabel = true;
            series5.Legend = "Legend1";
            series5.Name = "Atendidos";
            series6.ChartArea = "ChartArea1";
            series6.Color = Color.FromArgb(220, 53, 69);
            series6.IsValueShownAsLabel = true;
            series6.Legend = "Legend1";
            series6.Name = "Ausentes";
            series7.ChartArea = "ChartArea1";
            series7.Color = Color.FromArgb(108, 117, 125);
            series7.IsValueShownAsLabel = true;
            series7.Legend = "Legend1";
            series7.Name = "Cancelados";
            series8.ChartArea = "ChartArea1";
            series8.Color = Color.FromArgb(255, 193, 7);
            series8.IsValueShownAsLabel = true;
            series8.Legend = "Legend1";
            series8.Name = "Pendientes";
            chartFranja.Series.Add(series5);
            chartFranja.Series.Add(series6);
            chartFranja.Series.Add(series7);
            chartFranja.Series.Add(series8);
            chartFranja.Size = new Size(517, 279);
            chartFranja.TabIndex = 16;
            chartFranja.Text = "chart1";
            title2.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title2.ForeColor = Color.FromArgb(0, 48, 73);
            title2.Name = "Title1";
            title2.Text = "Distribución de Turnos por Franja Horaria";
            chartFranja.Titles.Add(title2);
            // 
            // dgvReporteFranja
            // 
            dgvReporteFranja.AllowUserToAddRows = false;
            dgvReporteFranja.AllowUserToDeleteRows = false;
            dgvReporteFranja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporteFranja.BackgroundColor = Color.White;
            dgvReporteFranja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporteFranja.Location = new Point(26, 309);
            dgvReporteFranja.Name = "dgvReporteFranja";
            dgvReporteFranja.ReadOnly = true;
            dgvReporteFranja.RowHeadersVisible = false;
            dgvReporteFranja.RowHeadersWidth = 51;
            dgvReporteFranja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporteFranja.Size = new Size(863, 279);
            dgvReporteFranja.TabIndex = 30;
            // 
            // panel4
            // 
            panel4.Controls.Add(lblKpiAusentismoFranja);
            panel4.Location = new Point(1213, 223);
            panel4.Name = "panel4";
            panel4.Size = new Size(161, 39);
            panel4.TabIndex = 29;
            // 
            // lblKpiAusentismoFranja
            // 
            lblKpiAusentismoFranja.AutoSize = true;
            lblKpiAusentismoFranja.Location = new Point(3, 10);
            lblKpiAusentismoFranja.Name = "lblKpiAusentismoFranja";
            lblKpiAusentismoFranja.Size = new Size(50, 20);
            lblKpiAusentismoFranja.TabIndex = 16;
            lblKpiAusentismoFranja.Text = "label3";
            // 
            // panel5
            // 
            panel5.Controls.Add(lblKpiEfectividadFranja);
            panel5.Location = new Point(629, 223);
            panel5.Name = "panel5";
            panel5.Size = new Size(185, 39);
            panel5.TabIndex = 28;
            // 
            // lblKpiEfectividadFranja
            // 
            lblKpiEfectividadFranja.AutoSize = true;
            lblKpiEfectividadFranja.Location = new Point(3, 10);
            lblKpiEfectividadFranja.Name = "lblKpiEfectividadFranja";
            lblKpiEfectividadFranja.Size = new Size(50, 20);
            lblKpiEfectividadFranja.TabIndex = 16;
            lblKpiEfectividadFranja.Text = "label2";
            // 
            // panel6
            // 
            panel6.Controls.Add(lblKpiTotalFranja);
            panel6.Location = new Point(28, 223);
            panel6.Name = "panel6";
            panel6.Size = new Size(161, 39);
            panel6.TabIndex = 17;
            // 
            // lblKpiTotalFranja
            // 
            lblKpiTotalFranja.AutoSize = true;
            lblKpiTotalFranja.Location = new Point(12, 10);
            lblKpiTotalFranja.Name = "lblKpiTotalFranja";
            lblKpiTotalFranja.Size = new Size(50, 20);
            lblKpiTotalFranja.TabIndex = 1;
            lblKpiTotalFranja.Text = "label3";
            // 
            // btnExportarPDFFranja
            // 
            btnExportarPDFFranja.Enabled = false;
            btnExportarPDFFranja.Location = new Point(756, 155);
            btnExportarPDFFranja.Name = "btnExportarPDFFranja";
            btnExportarPDFFranja.Size = new Size(149, 35);
            btnExportarPDFFranja.TabIndex = 27;
            btnExportarPDFFranja.Text = "Exportar PDF";
            btnExportarPDFFranja.UseVisualStyleBackColor = true;
            btnExportarPDFFranja.Click += btnExportarPDFDia_Click;
            // 
            // btnConsultarFranja
            // 
            btnConsultarFranja.Location = new Point(578, 155);
            btnConsultarFranja.Name = "btnConsultarFranja";
            btnConsultarFranja.Size = new Size(149, 35);
            btnConsultarFranja.TabIndex = 24;
            btnConsultarFranja.Text = "Consultar";
            btnConsultarFranja.UseVisualStyleBackColor = true;
            btnConsultarFranja.Click += btnConsultarDia_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVolver.Location = new Point(85, 679);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(112, 36);
            btnVolver.TabIndex = 16;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(1477, 727);
            Controls.Add(btnVolver);
            Controls.Add(tabControl1);
            Name = "FormReportes";
            Text = "Reportes";
            WindowState = FormWindowState.Maximized;
            Load += FormReportes_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReporteMedicos).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartMedicos).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFranja).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteFranja).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DateTimePicker dtpFechaHastaMed;
        private Button btnConsultarMed;
        private TabPage tabPage2;
        private Label lblDesdeMed;
        private Label lblHastaMed;
        private DateTimePicker dtpFechaDesdeMed;
        private DateTimePicker dateTimePicker4;
        private DateTimePicker dateTimePicker3;
        private ListBox listBox2;
        private ComboBox cmbEspecialidadMed;
        private Label lblEspecialidadMed;
        private Button btnExportarPDFMed;
        private Panel panel1;
        private DataGridView dgvReporteMedicos;
        private Panel panel3;
        private Panel panel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMedicos;
        private Label lblKpiTotalMedicos;
        private Label lblKpiAusentismoMedicos;
        private Label lblKpiEfectividadMedicos;
        private Button btnVolver;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel7;
        private ComboBox cmbMedicoMed;
        private Label lblMedicoMed;
        private Label lblEspecialidad;
        private ComboBox cmbEspecialidadFranja;
        private Label lblDesdeFranja;
        private DateTimePicker dtpFechaDesdeFranja;
        private Label lblHastaFranja;
        private DateTimePicker dtpFechaHastaFranja;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFranja;
        private DataGridView dgvReporteFranja;
        private Panel panel4;
        private Label lblKpiAusentismoFranja;
        private Panel panel5;
        private Label lblKpiEfectividadFranja;
        private Panel panel6;
        private Label lblKpiTotalFranja;
        private Button btnExportarPDFFranja;
        private Button btnConsultarFranja;
    }
}