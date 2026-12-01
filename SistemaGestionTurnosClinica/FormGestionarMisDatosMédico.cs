using Controladora;
using Entidades.Parámetros;
using Entidades.Personas;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarMisDatosMédico : Form
    {
        int idMedicoActual = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormGestionarMisDatosMédico()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarMisDatosMédico_Load(object sender, EventArgs e)
        {
            CargarCheckedListBox();
            CargarDatosRegistrados();
        }

        public void CargarCheckedListBox()
        {
            clbEspecialidades.DataSource = null;
            clbEspecialidades.DisplayMember = "Nombre";
            clbEspecialidades.ValueMember = "EspecialidadId";
            clbEspecialidades.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidadesActivas();
        }

        public void CargarDatosRegistrados()
        {
            var medicoActual = ControladoraMedicos.Instancia.BuscarMedicoPorId(idMedicoActual);

            if (medicoActual != null && medicoActual.Matricula != 0)
            {
                txtMatricula.Text = medicoActual.Matricula.ToString();

                for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                {
                    if (clbEspecialidades.Items[i] is Especialidad especialidadLista)
                    {
                        bool laTiene = medicoActual.Especialidades.Any(esp => esp.EspecialidadId == especialidadLista.EspecialidadId);
                        clbEspecialidades.SetItemChecked(i, laTiene);
                    }
                }
            }
            else
            {
                txtMatricula.Clear();

                for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                {
                    clbEspecialidades.SetItemChecked(i, false);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMatricula.Text) || !Regex.IsMatch(txtMatricula.Text.Trim(), @"^\d{4,9}$"))
                {
                    MessageBox.Show("Ingrese un número de matrícula válido (entre 4 y 9 dígitos numéricos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatricula.Focus();
                    return;
                }

                if (clbEspecialidades.CheckedItems.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar al menos una especialidad", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int matricula = int.Parse(txtMatricula.Text.Trim());

                List<int> idsEspecialidades = new List<int>();
                foreach (var item in clbEspecialidades.CheckedItems)
                {
                    if (item is Especialidad especialidadTildada)
                    {
                        idsEspecialidades.Add(especialidadTildada.EspecialidadId);
                    }
                }

                ControladoraMedicos.Instancia.RegistrarDatos(idMedicoActual, matricula, idsEspecialidades);

                MessageBox.Show($"Datos profesionales guardados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
