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

            // Recorro todos los controles que tenga el formulario
            foreach (Control control in controlPrincipal.Controls)
            {
                // BOTONES
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = ColorTranslator.FromHtml("#007BFF");
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                // TEXTBOX
                else if (control is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // COMBOBOX
                else if (control is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                // DATAGRIDVIEW
                else if (control is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.EnableHeadersVisualStyles = false; // Clave para poder pintar los títulos
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003049");
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.RowHeadersVisible = false; // Saca la columna gris inútil de la izquierda
                    dgv.GridColor = SystemColors.ControlLight;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Para que al hacer clic se seleccione toda la fila
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            // Fondo general limpio
            controlPrincipal.BackColor = ColorTranslator.FromHtml("#F4F6F9");
            controlPrincipal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Estilo para Paneles
            foreach (Control control in controlPrincipal.Controls)
            {
                // Panel Superior (Menu)
                if (control.Name == "panel1")
                {
                    control.BackColor = ColorTranslator.FromHtml("#007BFF");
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
                // Panel Lateral (Perfil)
                else if (control.Name == "panel2")
                {
                    control.BackColor = ColorTranslator.FromHtml("#E1E8F0"); // Gris azulado suave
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
                // Panel Central (Imagen)
                else if (control.HasChildren) // Recursividad para otros paneles
                {
                    AplicarEstiloMenuPrincipal(control);
                }
            }
        }
    }
}
