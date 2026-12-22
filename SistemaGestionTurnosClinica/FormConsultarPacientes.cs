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
        public FormConsultarPacientes()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarPacientes_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        private void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoPacienteId";
            cmbEstado.DataSource = ControladoraEstadosPaciente.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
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
            dgvPacientes.Columns.Clear();

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DNI",
                HeaderText = "DNI"
            });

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
                HeaderText = "Apellido",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            var listaPacientes = ControladoraPacientes.Instancia.ListarPacientesConUsuario();

            if (!string.IsNullOrWhiteSpace(textoBuscado))
            {
                string filtro = textoBuscado.Trim();

                listaPacientes = listaPacientes.Where(p =>
                    (p.Persona != null && p.Persona.NombreCompleto.Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
                    (p.Persona?.Usuario != null && p.Persona.Usuario.NombreUsuario.Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
                    (p.Persona != null && p.Persona.Dni.ToString().Contains(filtro))
                ).ToList();
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                listaPacientes = listaPacientes.Where(p => p.EstadoPacienteId == idEstado).ToList();
            }

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = listaPacientes;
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
            if (e.RowIndex >= 0 && dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente)
            {
                lblNombreCompletar.Text = paciente.Persona != null ? $"{paciente.Persona.Nombre} {paciente.Persona.Apellido}" : "-";
                lblTelefonoCompletar.Text = paciente.Persona != null ? paciente.Persona.Telefono.ToString() : "-";
                lblEmailCompletar.Text = paciente.Persona?.Mail ?? "-";

                if (paciente.Persona != null && paciente.Persona.Dni != 0)
                {
                    lblDniCompletar.Text = paciente.Persona.Dni.ToString();
                    lblFechaNacimientoCompletar.Text = paciente.FechaNacimiento?.ToString("dd/MM/yyyy") ?? "-";
                    lblTipoSangreCompletar.Text = paciente.TipoSangre?.GrupoYFactor ?? "No registrado";
                    lblEmpresaCompletar.Text = paciente.PlanObraSocial?.Empresa?.Nombre ?? "Particular / Sin Obra Social";
                    lblPlanCompletar.Text = paciente.PlanObraSocial?.Nombre ?? "-";
                }
                else
                {
                    lblDniCompletar.Text = "Sin registrar";
                    lblFechaNacimientoCompletar.Text = "-";
                    lblTipoSangreCompletar.Text = "-";
                    lblEmpresaCompletar.Text = "-";
                    lblPlanCompletar.Text = "-";
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusquedaRapida.Text = "";
            cmbEstado.SelectedIndex = -1;
            RefrescarGrilla();
        }

        private void dgvPacientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente)
            {
                switch (dgvPacientes.Columns[e.ColumnIndex].Name)
                {
                    case "DNI":
                        e.Value = paciente.Persona == null || paciente.Persona.Dni == 0 ? "Sin registrar" : paciente.Persona.Dni.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Usuario":
                        e.Value = paciente.Persona?.Usuario?.NombreUsuario ?? "Sin usuario";
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = paciente.Persona?.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = paciente.Persona?.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Estado":
                        e.Value = paciente.EstadoPaciente?.Nombre ?? "";
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
