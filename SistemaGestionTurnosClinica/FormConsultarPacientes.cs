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
    public partial class FormConsultarPacientes : Form
    {
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();

        public FormConsultarPacientes()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarPacientes_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla(string textoBuscado = "")
        {
            var listaPacientes = controladoraPacientes.ListarPacientes();

            if (!string.IsNullOrWhiteSpace(textoBuscado))
            {
                textoBuscado = textoBuscado.ToLower();

                listaPacientes = listaPacientes.Where(p =>
                    (p.Usuario != null && p.Usuario.Nombre.ToLower().Contains(textoBuscado)) ||
                    (p.Usuario != null && p.Usuario.Apellido.ToLower().Contains(textoBuscado)) ||
                    (p.Usuario != null && p.Usuario.NombreUsuario.ToLower().Contains(textoBuscado)) ||
                    p.DNI.ToString().Contains(textoBuscado)
                ).ToList();
            }

            dgvPacientes.DataSource = listaPacientes.Select(p => new
            {
                PacienteId = p.PersonaId,

                DNI = p.DNI,
                Usuario = p.Usuario != null ? p.Usuario.NombreUsuario : "",
                Nombre = p.Usuario != null ? p.Usuario.Nombre : "",
                Apellido = p.Usuario != null ? p.Usuario.Apellido : ""

            }).ToList();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla(txtBusquedaRapida.Text);
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idSeleccionado = Convert.ToInt32(dgvPacientes.Rows[e.RowIndex].Cells["PacienteId"].Value);

                var paciente = controladoraPacientes.BuscarPacientePorId(idSeleccionado);

                if (paciente != null)
                {
                    lblNombreCompletar.Text = paciente.Usuario.Nombre;
                    lblDniCompletar.Text = paciente.DNI.ToString();
                    lblFechaNacimientoCompletar.Text = paciente.FechaNacimiento.ToString();
                    lblTipoSangreCompletar.Text = paciente.TipoSangre.GrupoYFactor;
                    lblTelefono.Text = paciente.Usuario.Telefono.ToString();
                    lblEmailCompletar.Text = paciente.Usuario.Mail;
                    lblEmpresaCompletar.Text = paciente.PlanObraSocial.Empresa.Nombre;
                    lblPlanCompletar.Text = paciente.PlanObraSocial.Nombre;
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusquedaRapida.Text = "";
            RefrescarGrilla();
        }
    }
}
