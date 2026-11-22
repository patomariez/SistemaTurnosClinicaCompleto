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
            chartMedicos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvReporteMedicos = new DataGridView();
            panel3 = new Panel();
            lblKpiAusentismoMedicos = new Label();
            panel2 = new Panel();
            lblKpiEfectividadMedicos = new Label();
            panel1 = new Panel();
            lblKpiTotalMedicos = new Label();
            btnExportarPDFMed = new Button();
            cmbEspecialidadMed = new ComboBox();
            lblEspecialidadMed = new Label();
            lblMedicoMed = new Label();
            lblDesdeMed = new Label();
            lblHastaMed = new Label();
            cmbMedicoMed = new ComboBox();
            dtpFechaDesdeMed = new DateTimePicker();
            dtpFechaHastaMed = new DateTimePicker();
            btnConsultarMed = new Button();
            tabPage2 = new TabPage();
            chartDiario = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvReporteDiario = new DataGridView();
            panel4 = new Panel();
            lblKpiAusentismoDiario = new Label();
            panel5 = new Panel();
            lblKpiPromedioDiario = new Label();
            panel6 = new Panel();
            lblKpiTotalDia = new Label();
            btnExportarPDFDia = new Button();
            btnConsultarDia = new Button();
            btnVolver = new Button();
            dtpDiaReporte = new DateTimePicker();
            lblFechaReporte = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartMedicos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteMedicos).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteDiario).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(775, 643);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(chartMedicos);
            tabPage1.Controls.Add(dgvReporteMedicos);
            tabPage1.Controls.Add(panel3);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(btnExportarPDFMed);
            tabPage1.Controls.Add(cmbEspecialidadMed);
            tabPage1.Controls.Add(lblEspecialidadMed);
            tabPage1.Controls.Add(lblMedicoMed);
            tabPage1.Controls.Add(lblDesdeMed);
            tabPage1.Controls.Add(lblHastaMed);
            tabPage1.Controls.Add(cmbMedicoMed);
            tabPage1.Controls.Add(dtpFechaDesdeMed);
            tabPage1.Controls.Add(dtpFechaHastaMed);
            tabPage1.Controls.Add(btnConsultarMed);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(767, 610);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Reporte por Médico";
            tabPage1.UseVisualStyleBackColor = true;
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
            legend1.Alignment = StringAlignment.Center;
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            chartMedicos.Legends.Add(legend1);
            chartMedicos.Location = new Point(402, 316);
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
            chartMedicos.Size = new Size(345, 279);
            chartMedicos.TabIndex = 1;
            chartMedicos.Text = "chart1";
            title1.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title1.ForeColor = Color.FromArgb(0, 48, 73);
            title1.Name = "Title1";
            title1.Text = "Distribución de Turnos por Médico";
            chartMedicos.Titles.Add(title1);
            // 
            // dgvReporteMedicos
            // 
            dgvReporteMedicos.AllowUserToAddRows = false;
            dgvReporteMedicos.AllowUserToDeleteRows = false;
            dgvReporteMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporteMedicos.BackgroundColor = Color.White;
            dgvReporteMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporteMedicos.Location = new Point(32, 316);
            dgvReporteMedicos.Name = "dgvReporteMedicos";
            dgvReporteMedicos.ReadOnly = true;
            dgvReporteMedicos.RowHeadersVisible = false;
            dgvReporteMedicos.RowHeadersWidth = 51;
            dgvReporteMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporteMedicos.Size = new Size(355, 279);
            dgvReporteMedicos.TabIndex = 15;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblKpiAusentismoMedicos);
            panel3.Location = new Point(586, 271);
            panel3.Name = "panel3";
            panel3.Size = new Size(161, 39);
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
            // 
            // panel2
            // 
            panel2.Controls.Add(lblKpiEfectividadMedicos);
            panel2.Location = new Point(302, 271);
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
            // 
            // panel1
            // 
            panel1.Controls.Add(lblKpiTotalMedicos);
            panel1.Location = new Point(32, 271);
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
            // 
            // btnExportarPDFMed
            // 
            btnExportarPDFMed.Enabled = false;
            btnExportarPDFMed.Location = new Point(416, 213);
            btnExportarPDFMed.Name = "btnExportarPDFMed";
            btnExportarPDFMed.Size = new Size(149, 35);
            btnExportarPDFMed.TabIndex = 12;
            btnExportarPDFMed.Text = "Exportar PDF";
            btnExportarPDFMed.UseVisualStyleBackColor = true;
            btnExportarPDFMed.Click += btnExportarPDF_Click;
            // 
            // cmbEspecialidadMed
            // 
            cmbEspecialidadMed.FormattingEnabled = true;
            cmbEspecialidadMed.Location = new Point(319, 29);
            cmbEspecialidadMed.Name = "cmbEspecialidadMed";
            cmbEspecialidadMed.Size = new Size(177, 28);
            cmbEspecialidadMed.TabIndex = 11;
            cmbEspecialidadMed.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // lblEspecialidadMed
            // 
            lblEspecialidadMed.AutoSize = true;
            lblEspecialidadMed.Location = new Point(212, 37);
            lblEspecialidadMed.Name = "lblEspecialidadMed";
            lblEspecialidadMed.Size = new Size(96, 20);
            lblEspecialidadMed.TabIndex = 10;
            lblEspecialidadMed.Text = "Especialidad:";
            // 
            // lblMedicoMed
            // 
            lblMedicoMed.AutoSize = true;
            lblMedicoMed.Location = new Point(246, 76);
            lblMedicoMed.Name = "lblMedicoMed";
            lblMedicoMed.Size = new Size(62, 20);
            lblMedicoMed.TabIndex = 1;
            lblMedicoMed.Text = "Médico:";
            // 
            // lblDesdeMed
            // 
            lblDesdeMed.AutoSize = true;
            lblDesdeMed.Location = new Point(254, 119);
            lblDesdeMed.Name = "lblDesdeMed";
            lblDesdeMed.Size = new Size(54, 20);
            lblDesdeMed.TabIndex = 2;
            lblDesdeMed.Text = "Desde:";
            // 
            // lblHastaMed
            // 
            lblHastaMed.AutoSize = true;
            lblHastaMed.Location = new Point(258, 167);
            lblHastaMed.Name = "lblHastaMed";
            lblHastaMed.Size = new Size(50, 20);
            lblHastaMed.TabIndex = 3;
            lblHastaMed.Text = "Hasta:";
            // 
            // cmbMedicoMed
            // 
            cmbMedicoMed.FormattingEnabled = true;
            cmbMedicoMed.Location = new Point(319, 68);
            cmbMedicoMed.Name = "cmbMedicoMed";
            cmbMedicoMed.Size = new Size(177, 28);
            cmbMedicoMed.TabIndex = 4;
            // 
            // dtpFechaDesdeMed
            // 
            dtpFechaDesdeMed.Location = new Point(319, 114);
            dtpFechaDesdeMed.Name = "dtpFechaDesdeMed";
            dtpFechaDesdeMed.Size = new Size(274, 27);
            dtpFechaDesdeMed.TabIndex = 5;
            // 
            // dtpFechaHastaMed
            // 
            dtpFechaHastaMed.Location = new Point(319, 162);
            dtpFechaHastaMed.Name = "dtpFechaHastaMed";
            dtpFechaHastaMed.Size = new Size(274, 27);
            dtpFechaHastaMed.TabIndex = 6;
            // 
            // btnConsultarMed
            // 
            btnConsultarMed.Location = new Point(238, 213);
            btnConsultarMed.Name = "btnConsultarMed";
            btnConsultarMed.Size = new Size(149, 35);
            btnConsultarMed.TabIndex = 7;
            btnConsultarMed.Text = "Consultar";
            btnConsultarMed.UseVisualStyleBackColor = true;
            btnConsultarMed.Click += btnConsultar_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblFechaReporte);
            tabPage2.Controls.Add(dtpDiaReporte);
            tabPage2.Controls.Add(chartDiario);
            tabPage2.Controls.Add(dgvReporteDiario);
            tabPage2.Controls.Add(panel4);
            tabPage2.Controls.Add(panel5);
            tabPage2.Controls.Add(panel6);
            tabPage2.Controls.Add(btnExportarPDFDia);
            tabPage2.Controls.Add(btnConsultarDia);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(767, 610);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Reporte por Día";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // chartDiario
            // 
            chartArea2.AxisX.Interval = 1D;
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.LabelStyle.Angle = -25;
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartArea2.Name = "ChartArea1";
            chartDiario.ChartAreas.Add(chartArea2);
            legend2.Alignment = StringAlignment.Center;
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend2.Name = "Legend1";
            chartDiario.Legends.Add(legend2);
            chartDiario.Location = new Point(396, 309);
            chartDiario.Name = "chartDiario";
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
            chartDiario.Series.Add(series5);
            chartDiario.Series.Add(series6);
            chartDiario.Series.Add(series7);
            chartDiario.Series.Add(series8);
            chartDiario.Size = new Size(345, 279);
            chartDiario.TabIndex = 16;
            chartDiario.Text = "chart1";
            title2.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title2.ForeColor = Color.FromArgb(0, 48, 73);
            title2.Name = "Title1";
            title2.Text = "Distribución de Turnos por Día";
            chartDiario.Titles.Add(title2);
            // 
            // dgvReporteDiario
            // 
            dgvReporteDiario.AllowUserToAddRows = false;
            dgvReporteDiario.AllowUserToDeleteRows = false;
            dgvReporteDiario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporteDiario.BackgroundColor = Color.White;
            dgvReporteDiario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporteDiario.Location = new Point(26, 309);
            dgvReporteDiario.Name = "dgvReporteDiario";
            dgvReporteDiario.ReadOnly = true;
            dgvReporteDiario.RowHeadersVisible = false;
            dgvReporteDiario.RowHeadersWidth = 51;
            dgvReporteDiario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporteDiario.Size = new Size(355, 279);
            dgvReporteDiario.TabIndex = 30;
            // 
            // panel4
            // 
            panel4.Controls.Add(lblKpiAusentismoDiario);
            panel4.Location = new Point(582, 223);
            panel4.Name = "panel4";
            panel4.Size = new Size(161, 39);
            panel4.TabIndex = 29;
            // 
            // lblKpiAusentismoDiario
            // 
            lblKpiAusentismoDiario.AutoSize = true;
            lblKpiAusentismoDiario.Location = new Point(41, 10);
            lblKpiAusentismoDiario.Name = "lblKpiAusentismoDiario";
            lblKpiAusentismoDiario.Size = new Size(50, 20);
            lblKpiAusentismoDiario.TabIndex = 16;
            lblKpiAusentismoDiario.Text = "label3";
            // 
            // panel5
            // 
            panel5.Controls.Add(lblKpiPromedioDiario);
            panel5.Location = new Point(298, 223);
            panel5.Name = "panel5";
            panel5.Size = new Size(185, 39);
            panel5.TabIndex = 28;
            // 
            // lblKpiPromedioDiario
            // 
            lblKpiPromedioDiario.AutoSize = true;
            lblKpiPromedioDiario.Location = new Point(3, 10);
            lblKpiPromedioDiario.Name = "lblKpiPromedioDiario";
            lblKpiPromedioDiario.Size = new Size(50, 20);
            lblKpiPromedioDiario.TabIndex = 16;
            lblKpiPromedioDiario.Text = "label2";
            // 
            // panel6
            // 
            panel6.Controls.Add(lblKpiTotalDia);
            panel6.Location = new Point(28, 223);
            panel6.Name = "panel6";
            panel6.Size = new Size(161, 39);
            panel6.TabIndex = 17;
            // 
            // lblKpiTotalDia
            // 
            lblKpiTotalDia.AutoSize = true;
            lblKpiTotalDia.Location = new Point(12, 10);
            lblKpiTotalDia.Name = "lblKpiTotalDia";
            lblKpiTotalDia.Size = new Size(50, 20);
            lblKpiTotalDia.TabIndex = 1;
            lblKpiTotalDia.Text = "label3";
            // 
            // btnExportarPDFDia
            // 
            btnExportarPDFDia.Enabled = false;
            btnExportarPDFDia.Location = new Point(410, 141);
            btnExportarPDFDia.Name = "btnExportarPDFDia";
            btnExportarPDFDia.Size = new Size(149, 35);
            btnExportarPDFDia.TabIndex = 27;
            btnExportarPDFDia.Text = "Exportar PDF";
            btnExportarPDFDia.UseVisualStyleBackColor = true;
            btnExportarPDFDia.Click += btnExportarPDFDia_Click;
            // 
            // btnConsultarDia
            // 
            btnConsultarDia.Location = new Point(232, 141);
            btnConsultarDia.Name = "btnConsultarDia";
            btnConsultarDia.Size = new Size(149, 35);
            btnConsultarDia.TabIndex = 24;
            btnConsultarDia.Text = "Consultar";
            btnConsultarDia.UseVisualStyleBackColor = true;
            btnConsultarDia.Click += btnConsultarDia_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(85, 679);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(112, 36);
            btnVolver.TabIndex = 16;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // dtpDiaReporte
            // 
            dtpDiaReporte.Location = new Point(285, 67);
            dtpDiaReporte.Name = "dtpDiaReporte";
            dtpDiaReporte.Size = new Size(274, 27);
            dtpDiaReporte.TabIndex = 17;
            // 
            // lblFechaReporte
            // 
            lblFechaReporte.AutoSize = true;
            lblFechaReporte.Location = new Point(235, 72);
            lblFechaReporte.Name = "lblFechaReporte";
            lblFechaReporte.Size = new Size(35, 20);
            lblFechaReporte.TabIndex = 31;
            lblFechaReporte.Text = "Día:";
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(799, 727);
            Controls.Add(btnVolver);
            Controls.Add(tabControl1);
            Name = "FormReportes";
            Text = "FormReportes";
            WindowState = FormWindowState.Maximized;
            Load += FormReportes_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartMedicos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteMedicos).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiario).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteDiario).EndInit();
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
        private Label lblMedicoMed;
        private Label lblDesdeMed;
        private Label lblHastaMed;
        private ComboBox cmbMedicoMed;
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
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiario;
        private DataGridView dgvReporteDiario;
        private Panel panel4;
        private Label lblKpiAusentismoDiario;
        private Panel panel5;
        private Label lblKpiPromedioDiario;
        private Panel panel6;
        private Label lblKpiTotalDia;
        private Button btnExportarPDFDia;
        private Button btnConsultarDia;
        private Label lblFechaReporte;
        private DateTimePicker dtpDiaReporte;
    }
}