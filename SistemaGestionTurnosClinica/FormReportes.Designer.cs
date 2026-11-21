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
            btnExportarPDF = new Button();
            cmbEspecialidad = new ComboBox();
            lblEspecialidad = new Label();
            lblMedico = new Label();
            lblDesde = new Label();
            lblHasta = new Label();
            cmbMedico = new ComboBox();
            dtpFechaDesde = new DateTimePicker();
            dtpFechaHasta = new DateTimePicker();
            btnConsultar = new Button();
            tabPage2 = new TabPage();
            listBox2 = new ListBox();
            label7 = new Label();
            button2 = new Button();
            dateTimePicker4 = new DateTimePicker();
            dateTimePicker3 = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            btnVolver = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartMedicos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReporteMedicos).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            tabPage2.SuspendLayout();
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
            tabPage1.Controls.Add(btnExportarPDF);
            tabPage1.Controls.Add(cmbEspecialidad);
            tabPage1.Controls.Add(lblEspecialidad);
            tabPage1.Controls.Add(lblMedico);
            tabPage1.Controls.Add(lblDesde);
            tabPage1.Controls.Add(lblHasta);
            tabPage1.Controls.Add(cmbMedico);
            tabPage1.Controls.Add(dtpFechaDesde);
            tabPage1.Controls.Add(dtpFechaHasta);
            tabPage1.Controls.Add(btnConsultar);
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
            // btnExportarPDF
            // 
            btnExportarPDF.Enabled = false;
            btnExportarPDF.Location = new Point(416, 213);
            btnExportarPDF.Name = "btnExportarPDF";
            btnExportarPDF.Size = new Size(149, 35);
            btnExportarPDF.TabIndex = 12;
            btnExportarPDF.Text = "Exportar PDF";
            btnExportarPDF.UseVisualStyleBackColor = true;
            btnExportarPDF.Click += btnExportarPDF_Click;
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(319, 29);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(177, 28);
            cmbEspecialidad.TabIndex = 11;
            cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(212, 37);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 10;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(246, 76);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 1;
            lblMedico.Text = "Médico:";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(254, 119);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 20);
            lblDesde.TabIndex = 2;
            lblDesde.Text = "Desde:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(258, 167);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(50, 20);
            lblHasta.TabIndex = 3;
            lblHasta.Text = "Hasta:";
            // 
            // cmbMedico
            // 
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(319, 68);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(177, 28);
            cmbMedico.TabIndex = 4;
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Location = new Point(319, 114);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(274, 27);
            dtpFechaDesde.TabIndex = 5;
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Location = new Point(319, 162);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(274, 27);
            dtpFechaHasta.TabIndex = 6;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(238, 213);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(149, 35);
            btnConsultar.TabIndex = 7;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(listBox2);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(dateTimePicker4);
            tabPage2.Controls.Add(dateTimePicker3);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(767, 610);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Reporte por Día";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Items.AddRange(new object[] { "REPORTE DE TURNOS POR DÍA", "---------------------------------------", "", "Período: 01/04/2026 - 05/04/2026", "", "Fecha        Registrados     Atendidos", "---------------------------------------", "01/04/2026        25              20", "02/04/2026        18              16", "03/04/2026        30              28", "04/04/2026        22              19", "05/04/2026        27              24", "", "---------------------------------------", "Generado: 10/04/2026 14:35", "Usuario: faustomariez", "" });
            listBox2.Location = new Point(20, 240);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(366, 344);
            listBox2.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 198);
            label7.Name = "label7";
            label7.Size = new Size(88, 20);
            label7.TabIndex = 5;
            label7.Text = "Vista Previa:";
            // 
            // button2
            // 
            button2.Location = new Point(114, 131);
            button2.Name = "button2";
            button2.Size = new Size(130, 42);
            button2.TabIndex = 4;
            button2.Text = "Generar Archivo";
            button2.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker4
            // 
            dateTimePicker4.Location = new Point(98, 69);
            dateTimePicker4.Name = "dateTimePicker4";
            dateTimePicker4.Size = new Size(277, 27);
            dateTimePicker4.TabIndex = 3;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(98, 20);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(277, 27);
            dateTimePicker3.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 74);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 1;
            label6.Text = "Hasta:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 27);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 0;
            label5.Text = "Desde:";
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
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DateTimePicker dtpFechaHasta;
        private Button btnConsultar;
        private TabPage tabPage2;
        private Label lblMedico;
        private Label lblDesde;
        private Label lblHasta;
        private ComboBox cmbMedico;
        private DateTimePicker dtpFechaDesde;
        private Button button2;
        private DateTimePicker dateTimePicker4;
        private DateTimePicker dateTimePicker3;
        private Label label6;
        private Label label5;
        private ListBox listBox2;
        private Label label7;
        private ComboBox cmbEspecialidad;
        private Label lblEspecialidad;
        private Button btnExportarPDF;
        private Panel panel1;
        private DataGridView dgvReporteMedicos;
        private Panel panel3;
        private Panel panel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMedicos;
        private Label lblKpiTotalMedicos;
        private Label lblKpiAusentismoMedicos;
        private Label lblKpiEfectividadMedicos;
        private Button btnVolver;
    }
}