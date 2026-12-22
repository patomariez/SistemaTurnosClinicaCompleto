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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarMisDatosPaciente : Form
    {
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
            dtpFechaNacimiento.MaxDate = DateTime.Today;
        }

        public void CargarCombobox()
        {
            cmbTipoSanguineo.DataSource = null;
            cmbTipoSanguineo.DisplayMember = "GrupoYFactor";
            cmbTipoSanguineo.ValueMember = "TipoSangreId";
            cmbTipoSanguineo.DataSource = ControladoraTiposSangre.Instancia.ListarTiposSanguineos();
            cmbTipoSanguineo.SelectedIndex = -1;

            var listaEmpresas = ControladoraEmpresas.Instancia.ListarEmpresas().ToList();

            var empresaComodin = new Empresa
            {
                EmpresaId = 0,
                Nombre = "Particular / Sin Obra Social"
            };

            listaEmpresas.Insert(0, empresaComodin);

            cmbEmpresa.DataSource = null;
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = listaEmpresas;
            cmbEmpresa.SelectedIndex = -1;

            cmbPlan.DataSource = null;
            cmbPlan.DisplayMember = "Nombre";
            cmbPlan.ValueMember = "PlanId";
        }

        public void CargarDatosRegistrados()
        {
            var pacienteSeleccionado = ControladoraPacientes.Instancia.BuscarPacientePorIdUsuario(idUsuario);

            if (pacienteSeleccionado != null)
            {
                txtDni.Text = pacienteSeleccionado.Persona?.Dni != null && pacienteSeleccionado.Persona.Dni != 0
                            ? pacienteSeleccionado.Persona.Dni.ToString()
                            : "";
                dtpFechaNacimiento.Value = pacienteSeleccionado.FechaNacimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
                txtDireccion.Text = pacienteSeleccionado.Direccion;
                cmbTipoSanguineo.SelectedValue = pacienteSeleccionado.TipoSangreId;
                txtHistorial.Text = pacienteSeleccionado.HistorialMedico;

                if (pacienteSeleccionado.PlanObraSocial?.EmpresaId == null)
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
                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(idUsuario);
                txtDni.Text = persona?.Dni != null && persona.Dni != 0 ? persona.Dni.ToString() : "";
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
                if (string.IsNullOrWhiteSpace(txtDni.Text) || !Regex.IsMatch(txtDni.Text.Trim(), @"^\d{7,8}$"))
                {
                    MessageBox.Show("Ingrese un DNI válido (sin puntos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDni.Focus();
                    return;
                }

                DateOnly fechaNacimiento = DateOnly.FromDateTime(dtpFechaNacimiento.Value);
                DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

                if (fechaNacimiento > hoy)
                {
                    MessageBox.Show("La fecha de nacimiento no puede ser posterior al día de hoy", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpFechaNacimiento.Focus();
                    return;
                }

                if (fechaNacimiento < hoy.AddYears(-120))
                {
                    MessageBox.Show("Ingrese una fecha de nacimiento válida", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpFechaNacimiento.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDireccion.Text) || !Regex.IsMatch(txtDireccion.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,°]{3,100}$"))
                {
                    MessageBox.Show("Ingrese una dirección válida (sin símbolos como * / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDireccion.Focus();
                    return;
                }

                if (cmbTipoSanguineo.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un tipo sanguíneo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbEmpresa.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una obra social o la opción Particular", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int dni = int.Parse(txtDni.Text.Trim());
                string direccion = txtDireccion.Text.Trim();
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
                    if (!Regex.IsMatch(txtHistorial.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,:;()]+$"))
                    {
                        MessageBox.Show("El historial clínico contiene caracteres no permitidos (evite símbolos como * / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtHistorial.Focus();
                        return;
                    }

                    historial = txtHistorial.Text.Trim();
                }

                ControladoraPacientes.Instancia.RegistrarDatos(idUsuario, dni, fechaNacimiento, direccion, idTipoSangre, idPlanSeleccionado, historial);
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
            if (cmbEmpresa.SelectedValue is int idEmpresa)
            {
                if (idEmpresa == 0)
                {
                    cmbPlan.DataSource = null;
                    cmbPlan.Enabled = false;
                }
                else if (idEmpresa > 0)
                {
                    cmbPlan.Enabled = true;
                    cmbPlan.DataSource = null;
                    cmbPlan.DisplayMember = "Nombre";
                    cmbPlan.ValueMember = "PlanId";
                    cmbPlan.DataSource = ControladoraPlanes.Instancia.ListarPlanesPorEmpresa(idEmpresa);
                    cmbPlan.SelectedIndex = -1;
                }
            }
        }
    }
}
