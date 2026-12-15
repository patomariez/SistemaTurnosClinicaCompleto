using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGestionTurnosClinica
{
    public static class GestorDeEstilo
    {
        public static void AplicarEstiloMedico(Control controlPrincipal)
        {
            if (controlPrincipal is Form form)
            {
                form.BackColor = Color.FromArgb(217, 226, 236); // Celeste pastel
            }

            // Recorro los controles
            foreach (Control control in controlPrincipal.Controls)
            {
                // Si es botón
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = ColorTranslator.FromHtml("#007BFF"); // Azul clínico
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                // Si es textbox
                else if (control is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // Si es combobox
                else if (control is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                }
                // Si es datagridview
                else if (control is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.FixedSingle; 
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003049"); // Azul marino
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC"); // Blanco grisaceo
                    dgv.RowHeadersVisible = false;
                    dgv.GridColor = SystemColors.ControlLight;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.AllowUserToResizeColumns = false;
                    dgv.AllowUserToResizeRows = false;
                    dgv.AllowUserToAddRows = false;
                    dgv.AllowUserToDeleteRows = false;
                    dgv.MultiSelect = false;
                    dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                    dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor;
                }
                // Si es pestaña
                else if (control is TabPage tab)
                {
                    tab.UseVisualStyleBackColor = false;
                    tab.BackColor = Color.LightBlue;
                }
                // Si es panel
                else if (control is Panel pnl)
                {
                    if (pnl.BackColor == SystemColors.Control || pnl.BackColor == Color.White)
                    {
                        pnl.BackColor = ColorTranslator.FromHtml("#E2E8F0"); // Gris suave
                    }
                }
                // Si es gráfico
                else if (control is System.Windows.Forms.DataVisualization.Charting.Chart chart)
                {
                    chart.BackColor = Color.White;
                    chart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
                    chart.BorderlineColor = Color.LightGray;
                    chart.BorderlineWidth = 1;
                }

                // Si el control tiene más cosas adentro se vuelve a llamar a sí misma
                if (control.HasChildren)
                {
                    AplicarEstiloMedico(control);
                }
            }
        }

        public static void AplicarEstiloMenuPrincipal(Control controlPrincipal)
        {
            controlPrincipal.BackColor = ColorTranslator.FromHtml("#F4F6F9");
            controlPrincipal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Paneles
            foreach (Control control in controlPrincipal.Controls)
            {
                // Panel Superior
                if (control.Name == "panel1")
                {
                    control.BackColor = ColorTranslator.FromHtml("#007BFF"); // Azul clínico
                    foreach (Control cMenu in control.Controls)
                    {
                        if (cMenu is MenuStrip ms)
                        {
                            ms.BackColor = Color.Transparent;
                            ms.ForeColor = Color.Black;
                            ms.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                            ms.Padding = new Padding(10);
                        }
                    }
                }
                // Panel Lateral
                else if (control.Name == "panel2")
                {
                    control.BackColor = ColorTranslator.FromHtml("#E1E8F0"); // Gris azulado
                    control.Padding = new Padding(15);
                    foreach (Control cPerfil in control.Controls)
                    {
                        if (cPerfil is Button btn)
                        {
                            btn.FlatStyle = FlatStyle.Flat;
                            btn.FlatAppearance.BorderSize = 0;
                            btn.BackColor = ColorTranslator.FromHtml("#007BFF"); // Azul clínico
                            btn.ForeColor = Color.White;
                            btn.Cursor = Cursors.Hand;
                            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                        }
                    }
                }
                // Panel Central
                else if (control.HasChildren) // Recursividad para otros paneles
                {
                    AplicarEstiloMenuPrincipal(control);
                }
            }
        }
    }
}
