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

            dtpFechaNacimiento.MaxDate = DateTime.Today;
        }

        public void RefrescarGrilla()
        {
            dgvPacientes.AutoGenerateColumns = false;
            dgvPacientes.Columns.Clear();

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = ControladoraPacientes.Instancia.ListarPacientesActivos();
        }

        public void CargarCombobox()
        {
            var listaEmpresas = ControladoraEmpresas.Instancia.ListarEmpresas().ToList();
            listaEmpresas.Insert(0, new Empresa { EmpresaId = 0, Nombre = "Particular / Sin Obra Social" });

            cmbEmpresa.DataSource = null;
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = listaEmpresas;
            cmbEmpresa.SelectedIndex = -1;

            cmbPlan.DataSource = null;
            cmbPlan.DisplayMember = "Nombre";
            cmbPlan.ValueMember = "PlanId";

            cmbTipoSanguineo.DataSource = null;
            cmbTipoSanguineo.DisplayMember = "GrupoYFactor";
            cmbTipoSanguineo.ValueMember = "TipoSangreId";
            cmbTipoSanguineo.DataSource = ControladoraTiposSangre.Instancia.ListarTiposSanguineos();
            cmbTipoSanguineo.SelectedIndex = -1;
        }


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = ControladoraPacientes.Instancia.ListarPacientesActivos();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona?.Usuario != null && p.Persona.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(p => !string.IsNullOrWhiteSpace(p.Persona?.Mail) && p.Persona.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(p => p.Persona?.Telefono != null && p.Persona.Telefono.ToString()!.Contains(filtroTelefono));
            }

            txtDni.Clear();
            txtDireccion.Clear();
            cmbTipoSanguineo.SelectedIndex = -1;
            cmbEmpresa.SelectedIndex = -1;
            cmbPlan.DataSource = null;
            txtHistorial.Clear();
            dtpFechaNacimiento.Value = DateTime.Today;
            pacienteSeleccionado = null;
            lblPacienteSeleccionado.Text = "";
            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtTelefono.Clear();
            txtNombre.Clear();
            txtMail.Clear();
            txtHistorial.Clear();
            txtDni.Clear();
            txtDireccion.Clear();
            txtApellido.Clear();
            cmbEmpresa.SelectedIndex = -1;
            cmbPlan.DataSource = null;
            cmbTipoSanguineo.SelectedIndex = -1;
            dtpFechaNacimiento.Value = DateTime.Today;
            pacienteSeleccionado = null;
            lblPacienteSeleccionado.Text = "";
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

                int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);
                int? idPlan = null;

                if (idEmpresa != 0 && cmbPlan.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un plan correspondiente a la obra social", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbPlan.Focus();
                    return;
                }

                if (idEmpresa != 0)
                {
                    idPlan = Convert.ToInt32(cmbPlan.SelectedValue);
                }

                int dni = int.Parse(txtDni.Text);
                string direccion = txtDireccion.Text.Trim();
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

                    historial = txtHistorial.Text.Trim();
                }

                ControladoraPacientes.Instancia.RegistrarDatosPorPacienteId(pacienteSeleccionado.PacienteId, dni, fechaNacimiento, direccion, idTipoSangre, idPlan, historial); 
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
            if (e.RowIndex >= 0 && dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente && paciente.Persona != null)
            {
                pacienteSeleccionado = paciente;

                txtNombre.Text = pacienteSeleccionado.Persona.Nombre;
                txtApellido.Text = pacienteSeleccionado.Persona.Apellido;
                txtUsuario.Text = pacienteSeleccionado.Persona.Usuario?.NombreUsuario ?? "Sin usuario";
                txtMail.Text = pacienteSeleccionado.Persona.Mail ?? "";
                txtTelefono.Text = pacienteSeleccionado.Persona.Telefono.ToString() ?? "";
                lblUsuarioPaciente.Text = pacienteSeleccionado.Persona.Usuario?.NombreUsuario ?? pacienteSeleccionado.Persona.NombreCompleto;

                txtDni.Text = pacienteSeleccionado.Persona.Dni != 0
                    ? pacienteSeleccionado.Persona.Dni.ToString()
                    : "";

                dtpFechaNacimiento.Value = pacienteSeleccionado.FechaNacimiento.HasValue
                    ? pacienteSeleccionado.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.Today;

                txtDireccion.Text = pacienteSeleccionado.Direccion ?? "";
                txtHistorial.Text = pacienteSeleccionado.HistorialMedico ?? "";

                if (pacienteSeleccionado.TipoSangreId.HasValue)
                {
                    cmbTipoSanguineo.SelectedValue = pacienteSeleccionado.TipoSangreId.Value;
                }
                else
                {
                    cmbTipoSanguineo.SelectedIndex = -1;
                }

                if (pacienteSeleccionado.PlanObraSocial?.EmpresaId == null)
                {
                    cmbEmpresa.SelectedValue = 0;
                    cmbPlan.DataSource = null;
                }
                else
                {
                    cmbEmpresa.SelectedValue = pacienteSeleccionado.PlanObraSocial.EmpresaId;
                    cmbPlan.SelectedValue = pacienteSeleccionado.PlanObraSocialId;
                }
            }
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

        private void dgvPacientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente && paciente.Persona != null)
            {
                switch (dgvPacientes.Columns[e.ColumnIndex].Name)
                {
                    case "Usuario":
                        e.Value = paciente.Persona.Usuario?.NombreUsuario ?? "Sin usuario";
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = paciente.Persona.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = paciente.Persona.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Telefono":
                        e.Value = paciente.Persona.Telefono.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Email":
                        e.Value = paciente.Persona.Mail;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
