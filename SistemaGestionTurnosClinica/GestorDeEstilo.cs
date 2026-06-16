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
            // 1. Estilo base del Formulario o Panel principal
            // Usamos ColorTranslator para poder pasarle los códigos Hexadecimales directamente
            //controlPrincipal.BackColor = ColorTranslator.FromHtml("#D9E2EC"); // Gris casi blanco, muy limpio
            //controlPrincipal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            /*if (controlPrincipal is Form form)
            {
                form.AutoSize = true;
                form.AutoSizeMode = AutoSizeMode.GrowAndShrink; // Para que se encoja o estire exacto
                form.Padding = new Padding(20); // Le da un "aire" a los bordes para que nada quede pegado a la pared
                form.StartPosition = FormStartPosition.CenterScreen; // De yapa: que siempre aparezca en el centro
                
            }*/

            // 2. Recorremos todos los controles que tenga adentro el formulario
            foreach (Control control in controlPrincipal.Controls)
            {
                // --- ESTILO PARA BOTONES ---
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = ColorTranslator.FromHtml("#007BFF"); // Azul clínico vibrante
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                // --- ESTILO PARA CAJAS DE TEXTO ---
                else if (control is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // --- ESTILO PARA COMBOBOX (Desplegables) ---
                else if (control is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                // --- ESTILO PARA LAS TABLAS (Grillas de turnos) ---
                else if (control is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.EnableHeadersVisualStyles = false; // Clave para poder pintar los títulos
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003049"); // Azul oscuro para la cabecera
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.RowHeadersVisible = false; // Saca la columna gris inútil de la izquierda
                    dgv.GridColor = SystemColors.ControlLight;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Para que al hacer clic se seleccione toda la fila
                }

                // MAGIA: Si el control es un Panel o GroupBox y tiene más cosas adentro, se vuelve a llamar a sí misma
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

            // Estilo para Paneles (asumiendo que los creaste)
            foreach (Control control in controlPrincipal.Controls)
            {
                // Panel Superior (Menu)
                if (control.Name == "panel1") // Ajustá el nombre al tuyo
                {
                    control.BackColor = ColorTranslator.FromHtml("#007BFF");
                    foreach (Control cMenu in control.Controls)
                    {
                        if (cMenu is MenuStrip ms)
                        {
                            ms.BackColor = Color.Transparent; // El panel da el color
                            ms.ForeColor = Color.Black;
                            ms.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                            ms.Padding = new Padding(10);
                        }
                    }
                }
                // Panel Lateral (Perfil)
                else if (control.Name == "panel2") // Ajustá el nombre al tuyo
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
                    AplicarEstiloMenuPrincipal(control); // Si es el central, se estiliza aquí
                }
            }
        }
    }
}
