using Controladora;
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
    public partial class FormConsultarMédicos : Form
    {
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();

        public FormConsultarMédicos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarMédicos_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla(string textoBuscado = "")
        {
            dgvMedicos.AutoGenerateColumns = false;

            var listaMedicos = controladoraMedicos.ListarMedicos();

            if (!string.IsNullOrWhiteSpace(textoBuscado))
            {
                textoBuscado = textoBuscado.ToLower();

                listaMedicos = listaMedicos.Where(m =>
                    (m.Usuario != null && m.Usuario.Nombre.ToLower().Contains(textoBuscado)) ||
                    (m.Usuario != null && m.Usuario.Apellido.ToLower().Contains(textoBuscado)) ||
                    (m.Usuario != null && m.Usuario.NombreUsuario.ToLower().Contains(textoBuscado)) ||
                    m.Matricula.ToString().Contains(textoBuscado)
                ).ToList();
            }

            dgvMedicos.DataSource = listaMedicos.Select(m => new
            {
                PersonaId = m.PersonaId,

                Matricula = m.Matricula,
                Usuario = m.Usuario != null ? m.Usuario.NombreUsuario : "",
                Nombre = m.Usuario != null ? m.Usuario.Nombre : "",
                Apellido = m.Usuario != null ? m.Usuario.Apellido : ""

            }).ToList();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla(txtBusqueda.Text);
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idSeleccionado = Convert.ToInt32(dgvMedicos.Rows[e.RowIndex].Cells["PersonaId"].Value);

                var medico = controladoraMedicos.BuscarMedicoPorId(idSeleccionado);

                if (medico != null)
                {
                    lblNombreCompletar.Text = medico.Usuario.Nombre;
                    lblMatriculaCompletar.Text = medico.Matricula.ToString();
                    lblTelefonoCompletar.Text = medico.Usuario.Telefono.ToString();
                    lblEmailCompletar.Text = medico.Usuario.Mail;

                    lstEspecialidades.DataSource = null;
                    lstEspecialidades.DataSource = medico.Especialidades.ToList();
                    lstEspecialidades.DisplayMember = "Nombre";

                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            RefrescarGrilla();
        }
    }
}
