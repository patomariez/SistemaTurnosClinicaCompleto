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
    public partial class FormConsultarMédicos : Form
    {
        public FormConsultarMédicos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarMédicos_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        private void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoUsuarioId";
            cmbEstado.DataSource = ControladoraEstadosUsuario.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
        }

        public void RefrescarGrilla(string textoBuscado = "")
        {
            lblNombreCompletar.Text = "";
            lblMatriculaCompletar.Text = "";
            lblTelefonoCompletar.Text = "";
            lblEmailCompletar.Text = "";
            lstEspecialidades.DataSource = null;

            dgvMedicos.AutoGenerateColumns = false;
            dgvMedicos.Columns.Clear();

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Matricula",
                DataPropertyName = "Matricula",
                HeaderText = "Matrícula"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosConUsuario();
            
            if (!string.IsNullOrWhiteSpace(textoBuscado))
            {
                string filtro = textoBuscado.Trim();

                listaMedicos = listaMedicos.Where(m => m.Usuario?.NombreCompleto.Contains(filtro, StringComparison.OrdinalIgnoreCase) == true ||
                    m.Usuario?.NombreUsuario.Contains(filtro, StringComparison.OrdinalIgnoreCase) == true ||
                    m.Matricula.ToString().Contains(filtro)
                ).ToList();
            }
            if (cmbEstado.SelectedIndex >= 0)
            {
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                listaMedicos = listaMedicos.Where(m => m.Usuario?.EstadoUsuarioId == idEstado).ToList();
            }

            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = listaMedicos;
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
            if (e.RowIndex >= 0 && dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico)
            {
                lblNombreCompletar.Text = medico.Usuario != null ? $"{medico.Usuario.NombreCompleto}" : "-";
                lblMatriculaCompletar.Text = medico.Matricula == 0 ? "Sin registrar" : medico.Matricula.ToString();
                lblTelefonoCompletar.Text = medico.Usuario != null ? medico.Usuario.Telefono.ToString() : "-";
                lblEmailCompletar.Text = medico.Usuario?.Mail ?? "-";

                lstEspecialidades.DataSource = null;
                lstEspecialidades.DisplayMember = "Nombre";
                lstEspecialidades.DataSource = medico.Especialidades.Where(e => e.EstadoEspecialidadId == 1).ToList();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            cmbEstado.SelectedIndex = -1;
            RefrescarGrilla();
        }

        private void dgvMedicos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico)
            {
                switch (dgvMedicos.Columns[e.ColumnIndex].Name)
                {
                    case "Matricula":
                        e.Value = medico.Matricula == 0 ? "Sin registrar" : medico.Matricula.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Usuario":
                        e.Value = medico.Usuario?.NombreUsuario;
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = medico.Usuario?.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = medico.Usuario?.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Estado":
                        e.Value = medico.Usuario?.EstadoUsuario?.Nombre;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
