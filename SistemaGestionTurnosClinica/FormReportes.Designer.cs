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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label4 = new Label();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            button1 = new Button();
            tabPage2 = new TabPage();
            listBox2 = new ListBox();
            label7 = new Label();
            button2 = new Button();
            dateTimePicker4 = new DateTimePicker();
            dateTimePicker3 = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            lblEspecialidad = new Label();
            comboBox2 = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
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
            tabControl1.Size = new Size(412, 643);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(comboBox2);
            tabPage1.Controls.Add(lblEspecialidad);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(listBox1);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(dateTimePicker2);
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(404, 610);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Reporte por Médico";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 251);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 9;
            label4.Text = "Vista Previa:";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "REPORTE DE TURNOS POR MÉDICO", "---------------------------------------", "", "Período: 01/04/2026 - 10/04/2026", "", "Médico: Dr. Juan Pérez", "", "Cantidad de turnos: 35", "", "---------------------------------------", "Generado: 10/04/2026 14:32", "Usuario: faustomariez" });
            listBox1.Location = new Point(32, 274);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(310, 324);
            listBox1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 66);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 1;
            label1.Text = "Médico:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 109);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 2;
            label2.Text = "Desde:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 157);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 3;
            label3.Text = "Hasta:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(113, 58);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(177, 28);
            comboBox1.TabIndex = 4;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(113, 104);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(274, 27);
            dateTimePicker1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(113, 152);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(274, 27);
            dateTimePicker2.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(113, 204);
            button1.Name = "button1";
            button1.Size = new Size(149, 35);
            button1.TabIndex = 7;
            button1.Text = "Generar Archivo";
            button1.UseVisualStyleBackColor = true;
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
            tabPage2.Size = new Size(404, 610);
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
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(6, 27);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 10;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(113, 19);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(177, 28);
            comboBox2.TabIndex = 11;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(217, 226, 236);
            ClientSize = new Size(429, 667);
            Controls.Add(tabControl1);
            Name = "FormReportes";
            Text = "FormReportes";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DateTimePicker dateTimePicker2;
        private Button button1;
        private TabPage tabPage2;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private DateTimePicker dateTimePicker1;
        private ListBox listBox1;
        private Label label4;
        private Button button2;
        private DateTimePicker dateTimePicker4;
        private DateTimePicker dateTimePicker3;
        private Label label6;
        private Label label5;
        private ListBox listBox2;
        private Label label7;
        private ComboBox comboBox2;
        private Label lblEspecialidad;
    }
}