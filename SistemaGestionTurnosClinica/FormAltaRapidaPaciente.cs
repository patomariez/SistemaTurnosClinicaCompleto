using Controladora;
using Entidades.Personas;
using SistemaGestionTurnosClinica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormAltaRapidaPaciente : Form
    {
        public Paciente? pacienteCreado {  get; private set; }

        public FormAltaRapidaPaciente()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAltaRapidaPaciente_Load(object sender, EventArgs e)
        {
            dtpFechaNacimiento.MaxDate = DateTime.Today;
            dtpFechaNacimiento.ShowCheckBox = true;
            dtpFechaNacimiento.Checked = false;

            CargarEmpresas();
        }

        private void CargarEmpresas()
        {
            var empresas = ControladoraEmpresas.Instancia.ListarEmpresas().Select(emp => new { emp.EmpresaId, emp.Nombre }).ToList();
            empresas.Insert(0, new { EmpresaId = 0, Nombre = "Particular / Sin Obra Social" });

            cmbEmpresa.DataSource = null;
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = empresas;
            cmbEmpresa.SelectedIndex = 0;

            cmbPlan.DataSource = null;
            cmbPlan.Enabled = false;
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

                if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{2,50}$"))
                {
                    MessageBox.Show("Ingrese un nombre válido (solo letras)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellido.Text) || !Regex.IsMatch(txtApellido.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{2,50}$"))
                {
                    MessageBox.Show("Ingrese un apellido válido (solo letras)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApellido.Focus();
                    return;
                }

                long? telefono = null;
                if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
                {
                    if (!Regex.IsMatch(txtTelefono.Text.Trim(), @"^\d{8,15}$"))
                    {
                        MessageBox.Show("Ingrese un teléfono válido (solo números, entre 8 y 15 dígitos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTelefono.Focus();
                        return;
                    }

                    telefono = long.Parse(txtTelefono.Text.Trim());
                }

                string? mail = null;
                if (!string.IsNullOrWhiteSpace(txtMail.Text))
                {
                    try
                    {
                        var direccionMail = new MailAddress(txtMail.Text.Trim());
                        if (direccionMail.Address != txtMail.Text.Trim())
                        {
                            throw new Exception();
                        }
                        mail = txtMail.Text.Trim();
                    }
                    catch
                    {
                        MessageBox.Show("Ingrese un correo electrónico válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMail.Focus();
                        return;
                    }
                }

                DateOnly? fechaNacimiento = null;
                if (dtpFechaNacimiento.Checked)
                {
                    fechaNacimiento = DateOnly.FromDateTime(dtpFechaNacimiento.Value);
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
                }

                if (cmbEmpresa.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una obra social o la opción Particular", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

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

                int dni = int.Parse(txtDni.Text.Trim());
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();

                pacienteCreado = ControladoraPacientes.Instancia.RegistrarPacienteSinUsuario(dni, nombre, apellido, telefono, mail, idPlanSeleccionado, fechaNacimiento);
                MessageBox.Show("Paciente registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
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
