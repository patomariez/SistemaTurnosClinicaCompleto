using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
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
    public partial class FormConsultarTurnos : Form
    {
        public FormConsultarTurnos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarTurnos_Load(object sender, EventArgs e)
        {
            dtpFecha.Enabled = false;
            CargarCombobox();
        }

        private void CargarCombobox()
        {
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidades();
            cmbEspecialidad.SelectedIndex = -1;

            cmbPaciente.DisplayMember = "NombreCompleto";
            cmbPaciente.ValueMember = "PacienteId";
            cmbPaciente.DataSource = null;
            cmbPaciente.DataSource = ControladoraPacientes.Instancia.ListarPacientesConUsuario().Select(p => new
            {
                PacienteId = p.PersonaId,
                NombreCompleto = p.Usuario.NombreCompleto
            }).ToList();
            cmbPaciente.SelectedIndex = -1;

            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoTurnoId";
            cmbEstado.DataSource = null;
            cmbEstado.DataSource = ControladoraEstadosTurno.Instancia.ListarEstadosTurno();
            cmbEstado.SelectedIndex = -1;

            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.DataSource = null;
            cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosConUsuario().Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario.NombreCompleto
            }).ToList();
            cmbMedico.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<Turno> resultados = ControladoraTurnos.Instancia.ListarTurnos();

            if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                resultados = resultados.Where(t => t.EspecialidadId == idEspecialidad);
            }

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedico = Convert.ToInt32(cmbMedico.SelectedValue);
                resultados = resultados.Where(t => t.MedicoId == idMedico);
            }

            if (cmbPaciente.SelectedIndex >= 0)
            {
                int idPaciente = Convert.ToInt32(cmbPaciente.SelectedValue);
                resultados = resultados.Where(t => t.PacienteId == idPaciente);
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(t => t.EstadoTurnoId == idEstado);
            }

            if (cbFecha.Checked)
            {
                DateOnly fechaFiltro = DateOnly.FromDateTime(dtpFecha.Value);
                resultados = resultados.Where(t => t.Fecha == fechaFiltro);
            }

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = resultados.ToList();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedItem is Especialidad especialidadSeleccionada)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                cmbMedico.DataSource = null;
                cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosPorEspecialidad(idEspecialidad).Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.Usuario.NombreCompleto // Creo un objeto temporal con esas dos propiedades para poder mostrarlas
                }).ToList();
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void cbFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFecha.Enabled = cbFecha.Checked;
        }
    }
}
