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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarMisDatosMédico : Form
    {
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();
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
            clbEspecialidades.DataSource = controladoraEspecialidades.ListarEspecialidades();
            clbEspecialidades.DisplayMember = "Nombre";
            clbEspecialidades.ValueMember = "EspecialidadId";
        }

        public void CargarDatosRegistrados()
        {
            var medicoActual = controladoraMedicos.BuscarMedicoPorId(idMedicoActual);

            if (medicoActual != null && medicoActual.Matricula != 0)
            {
                txtMatricula.Text = medicoActual.Matricula.ToString();

                for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                {
                    Especialidad especialidadLista = (Especialidad)clbEspecialidades.Items[i];

                    bool laTiene = medicoActual.Especialidades.Any(esp => esp.EspecialidadId == especialidadLista.EspecialidadId);
                    clbEspecialidades.SetItemChecked(i, laTiene);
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
                if (string.IsNullOrEmpty(txtMatricula.Text) || clbEspecialidades.CheckedItems.Count == 0)
                {
                    MessageBox.Show("Recuerde completar el campo matrícula y seleccionar al menos una especialidad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int matricula = int.Parse(txtMatricula.Text);

                List<int> idsEspecialidades = new List<int>();
                foreach (var item in clbEspecialidades.CheckedItems)
                {
                    Especialidad especialidadTildada = (Especialidad)item;
                    idsEspecialidades.Add(especialidadTildada.EspecialidadId);
                }

                controladoraMedicos.RegistrarDatos(idMedicoActual, matricula, idsEspecialidades);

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
