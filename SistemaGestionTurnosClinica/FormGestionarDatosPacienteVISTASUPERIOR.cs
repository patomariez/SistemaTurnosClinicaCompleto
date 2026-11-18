using Controladora;
using Entidades.Parámetros;
using Entidades.Personas;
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
    public partial class FormGestionarDatosPacienteVISTASUPERIOR : Form
    {
        public Paciente pacienteSeleccionado;

        public FormGestionarDatosPacienteVISTASUPERIOR()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarDatosPacienteVISTASUPERIOR_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void RefrescarGrilla()
        {
            var listaPacientes = ControladoraPacientes.Instancia.ListarPacientesConUsuario();

            dgvPacientes.AutoGenerateColumns = false;
            dgvPacientes.Columns.Clear();

            dgvPacientes.DataSource = listaPacientes.Select(p => new
            {
                PacienteId = p.PersonaId,

                Usuario = p.Usuario != null ? p.Usuario.NombreUsuario : "",
                Nombre = p.Usuario != null ? p.Usuario.Nombre : "",
                Apellido = p.Usuario != null ? p.Usuario.Apellido : "",
                Telefono = p.Usuario != null ? p.Usuario.Telefono : 0,
                Email = p.Usuario != null ? p.Usuario.Mail : "",

                Estado = (p.Usuario != null && p.Usuario.EstadoUsuario != null) ? p.Usuario.EstadoUsuario.Nombre : "Sin Estado"

            }).ToList();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = ControladoraEstadosUsuario.Instancia.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        public void CargarCombobox()
        {
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DataSource = ControladoraEmpresas.Instancia.ListarEmpresas();
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";

            cmbPlan.DataSource = null;
            cmbPlan.DataSource = ControladoraPlanes.Instancia.ListarPlanes();
            cmbPlan.DisplayMember = "Nombre";
            cmbPlan.ValueMember = "PlanId";

            cmbTipoSanguineo.DataSource = null;
            cmbTipoSanguineo.DataSource = ControladoraTiposSangre.Instancia.ListarTiposSanguineos();
            cmbTipoSanguineo.DisplayMember = "Nombre";
            cmbTipoSanguineo.ValueMember = "TipoSangreId";
        }


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = ControladoraPacientes.Instancia.ListarPacientesConUsuario();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Telefono.ToString().Contains(filtroTelefono));
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.EstadoUsuarioId == filtroEstado);
            }

            var listaAplanada = resultados.Select(p => new
            {
                PacienteId = p.PersonaId,
                Usuario = p.Usuario != null ? p.Usuario.NombreUsuario : "",
                Nombre = p.Usuario != null ? p.Usuario.Nombre : "",
                Apellido = p.Usuario != null ? p.Usuario.Apellido : "",
                Telefono = p.Usuario != null ? p.Usuario.Telefono : 0,
                Email = p.Usuario != null ? p.Usuario.Mail : "",
                Estado = (p.Usuario != null && p.Usuario.EstadoUsuario != null) ? p.Usuario.EstadoUsuario.Nombre : "Sin Estado"
            }).ToList();

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = listaAplanada;
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (pacienteSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un paciente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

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

                int idPacienteActual = pacienteSeleccionado.PersonaId;

                int dni = int.Parse(txtDni.Text);
                string direccion = txtDireccion.Text;
                int idTipoSangre = Convert.ToInt32(cmbTipoSanguineo.SelectedValue);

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

                    historial = txtHistorial.Text;
                }

                int idPlan = Convert.ToInt32(cmbPlan.SelectedValue);

                ControladoraPacientes.Instancia.RegistrarDatos(idPacienteActual, dni, fechaNacimiento, direccion, idTipoSangre, idPlan, historial);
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

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvPacientes.Rows[e.RowIndex].DataBoundItem;

                int idSeleccionado = filaOculta.PacienteId;
                pacienteSeleccionado = ControladoraPacientes.Instancia.BuscarPacientePorId(idSeleccionado);
                if (pacienteSeleccionado == null) return;

                txtNombre.Text = pacienteSeleccionado.Usuario.Nombre;
                txtApellido.Text = pacienteSeleccionado.Usuario.Apellido;
                txtUsuario.Text = pacienteSeleccionado.Usuario.NombreUsuario;
                txtMail.Text = pacienteSeleccionado.Usuario.Mail;
                txtTelefono.Text = pacienteSeleccionado.Usuario.Telefono.ToString();
                cmbEstado.SelectedValue = pacienteSeleccionado.Usuario.EstadoUsuarioId;

                lblUsuarioPaciente.Text = pacienteSeleccionado.Usuario.NombreUsuario;

                if (pacienteSeleccionado.DNI != 0)
                {
                    txtDni.Text = pacienteSeleccionado.DNI.ToString();
                    dtpFechaNacimiento.Value = pacienteSeleccionado.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                    txtDireccion.Text = pacienteSeleccionado.Direccion;
                    cmbTipoSanguineo.SelectedValue = pacienteSeleccionado.TipoSangreId;
                    txtHistorial.Text = pacienteSeleccionado.HistorialMedico;
                    cmbPlan.SelectedValue = pacienteSeleccionado.PlanObraSocialId; ;
                }
                else
                {
                    txtDni.Clear();
                    dtpFechaNacimiento.Value = DateTime.Now;
                    txtDireccion.Clear();
                    cmbTipoSanguineo.SelectedIndex = -1;
                    txtHistorial.Clear();
                    cmbPlan.SelectedIndex = -1; ;
                }
            }
        }

        private void cmbEmpresa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmpresa.SelectedItem is Empresa empresaSeleccionada)
            {
                cmbPlan.DataSource = null;
                cmbPlan.DataSource = ControladoraPlanes.Instancia.ListarPlanesPorEmpresa(empresaSeleccionada.EmpresaId);
                cmbPlan.DisplayMember = "Nombre";
                cmbPlan.ValueMember = "PlanId";
            }
        }
    }
}
