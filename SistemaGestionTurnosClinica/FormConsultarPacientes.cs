using Controladora;
using Entidades.Personas;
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
            lblNombreCompletar.Text = "";
            lblDniCompletar.Text = "";
            lblFechaNacimientoCompletar.Text = "";
            lblTipoSangreCompletar.Text = "";
            lblTelefonoCompletar.Text = "";
            lblEmailCompletar.Text = "";
            lblEmpresaCompletar.Text = "";
            lblPlanCompletar.Text = "";

            dgvPacientes.AutoGenerateColumns = false;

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
                Usuario = p.Usuario.NombreUsuario,
                Nombre = p.Usuario.Nombre,
                Apellido = p.Usuario.Apellido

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
                dynamic filaOculta = dgvPacientes.Rows[e.RowIndex].DataBoundItem;
                int idPaciente = filaOculta.PacienteId;
                var paciente = controladoraPacientes.BuscarPacientePorId(idPaciente);

                if (paciente != null)
                {
                    lblNombreCompletar.Text = paciente.Usuario.Nombre;
                    lblDniCompletar.Text = paciente.DNI.ToString();
                    lblFechaNacimientoCompletar.Text = paciente.FechaNacimiento.ToString();
                    lblTipoSangreCompletar.Text = paciente.TipoSangre.GrupoYFactor();
                    lblTelefonoCompletar.Text = paciente.Usuario.Telefono.ToString();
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
