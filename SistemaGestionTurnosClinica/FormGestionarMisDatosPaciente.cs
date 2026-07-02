using Controladora;
using Entidades.Parámetros;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarMisDatosPaciente : Form
    {
        public ControladoraTiposSangre controladoraTiposSanguineo = new ControladoraTiposSangre();
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
        public ControladoraPlanes controladoraPlanes = new ControladoraPlanes();
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();
        int idUsuario = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormGestionarMisDatosPaciente()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarMisDatosPaciente_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            CargarDatosRegistrados();
        }

        public void CargarCombobox()
        {
            cmbTipoSanguineo.DataSource = null;
            cmbTipoSanguineo.DataSource = controladoraTiposSanguineo.ListarTiposSanguineos();
            cmbTipoSanguineo.DisplayMember = "GrupoYFactor";
            cmbTipoSanguineo.ValueMember = "TipoSangreId";
            cmbTipoSanguineo.SelectedIndex = -1;

            var listaEmpresas = controladoraEmpresas.ListarEmpresas().ToList();

            var empresaComodin = new Empresa
            {
                EmpresaId = 0,
                Nombre = "Particular / Sin Obra Social"
            };

            listaEmpresas.Insert(0, empresaComodin);

            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DataSource = listaEmpresas;
            cmbEmpresa.SelectedIndex = -1;

            cmbPlan.DataSource = null;
            cmbPlan.DisplayMember = "Nombre";
            cmbPlan.ValueMember = "PlanId";
        }

        public void CargarDatosRegistrados()
        {
            var pacienteSeleccionado = controladoraPacientes.BuscarPacientePorIdUsuario(idUsuario);

            if (pacienteSeleccionado != null)
            {
                txtDni.Text = pacienteSeleccionado.DNI.ToString();
                dtpFechaNacimiento.Value = pacienteSeleccionado.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                txtDireccion.Text = pacienteSeleccionado.Direccion;
                cmbTipoSanguineo.SelectedValue = pacienteSeleccionado.TipoSangreId;
                txtHistorial.Text = pacienteSeleccionado.HistorialMedico;

                if (pacienteSeleccionado.PlanObraSocial.EmpresaId == null)
                {
                    cmbEmpresa.SelectedValue = 0;
                }
                else
                {
                    cmbEmpresa.SelectedValue = pacienteSeleccionado.PlanObraSocial.EmpresaId;
                    cmbPlan.SelectedValue = pacienteSeleccionado.PlanObraSocialId;
                }
            }
            else
            {
                txtDni.Clear();
                dtpFechaNacimiento.Value = DateTime.Now;
                txtDireccion.Clear();
                cmbTipoSanguineo.SelectedIndex = -1;
                txtHistorial.Clear();
                cmbPlan.SelectedIndex = -1;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDni.Text) || string.IsNullOrEmpty(txtDireccion.Text) || cmbTipoSanguineo.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde completar todos los campos y seleccionar solo un plan", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbEmpresa.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una obra social o la opción Particular", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int dni = int.Parse(txtDni.Text);
                DateOnly fechaNacimiento = DateOnly.FromDateTime(dtpFechaNacimiento.Value);
                string direccion = txtDireccion.Text;
                int idTipoSangre = Convert.ToInt32(cmbTipoSanguineo.SelectedValue);
                int idEmpresaSeleccionada = Convert.ToInt32(cmbEmpresa.SelectedValue);
                int? idPlanSeleccionado = null;

                if (idEmpresaSeleccionada != 0 && cmbPlan.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un plan correspondiente a la obra social", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (idEmpresaSeleccionada != 0)
                {
                    idPlanSeleccionado = Convert.ToInt32(cmbPlan.SelectedValue);
                }

                string historial;
                if (string.IsNullOrWhiteSpace(txtHistorial.Text))
                {
                    historial = "No hay historial";
                }
                else
                {
                    historial = txtHistorial.Text;
                }

                controladoraPacientes.RegistrarDatos(idUsuario, dni, fechaNacimiento, direccion, idTipoSangre, idPlanSeleccionado, historial);
                MessageBox.Show("Datos clínicos modificados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void cmbEmpresa_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);

            if (idEmpresa == 0)
            {
                cmbPlan.DataSource = null;
            }
            else
            {
                if (cmbEmpresa.SelectedItem is Empresa empresaSeleccionada)
                {
                    cmbPlan.DataSource = null;
                    cmbPlan.DataSource = controladoraPlanes.ListarPlanesPorEmpresa(empresaSeleccionada.EmpresaId);
                    cmbPlan.DisplayMember = "Nombre";
                    cmbPlan.ValueMember = "PlanId";
                    cmbPlan.SelectedIndex = -1;
                }
            }

        }
    }
}
