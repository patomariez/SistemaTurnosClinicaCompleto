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
            RefrescarGrilla();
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

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Matricula", DataPropertyName = "Matricula", HeaderText = "Matrícula" });
            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario", HeaderText = "Usuario" });
            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre" });
            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Apellido", HeaderText = "Apellido", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosActivosConUsuario();

            if (!string.IsNullOrWhiteSpace(textoBuscado))
            {
                string filtro = textoBuscado.Trim().ToLower();

                listaMedicos = listaMedicos.Where(m =>
                    (m.Usuario != null && m.Usuario.Nombre.ToLower().Contains(filtro)) ||
                    (m.Usuario != null && m.Usuario.Apellido.ToLower().Contains(filtro)) ||
                    (m.Usuario != null && m.Usuario.NombreUsuario.ToLower().Contains(filtro)) ||
                    m.Matricula.ToString().Contains(filtro)
                ).ToList();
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
                lblNombreCompletar.Text = medico.Usuario != null ? $"{medico.Usuario.Nombre} {medico.Usuario.Apellido}" : "-";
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
                }
            }
        }
    }
}
