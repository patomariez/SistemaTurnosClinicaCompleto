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
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaGestionTurnosClinica
{
    public partial class FormRegistrarDatosMedico : Form
    {
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();
        public Medico medicoSeleccionado;

        public FormRegistrarDatosMedico()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarDatosMedico_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCheckedListBox();
        }

        public void RefrescarGrilla()
        {
            var listaMedicos = controladoraMedicos.ListarMedicosConUsuario();

            dgvMedicos.DataSource = listaMedicos.Select(m => new
            {
                MedicoId = m.MedicoId,

                Usuario = m.Usuario != null ? m.Usuario.NombreUsuario : "",
                Nombre = m.Usuario != null ? m.Usuario.Nombre : "",
                Apellido = m.Usuario != null ? m.Usuario.Apellido : "",
                Telefono = m.Usuario != null ? m.Usuario.Telefono : 0,
                Email = m.Usuario != null ? m.Usuario.Mail : "",

                Estado = (m.Usuario != null && m.Usuario.Estado != null) ? m.Usuario.Estado.Nombre : "Sin Estado"

            }).ToList();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        public void CargarCheckedListBox()
        {
            clbEspecialidades.DataSource = null;
            clbEspecialidades.DataSource = controladoraEspecialidades.ListarEspecialidades();
            clbEspecialidades.DisplayMember = "Nombre";
            clbEspecialidades.ValueMember = "EspecialidadId";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Medico> resultados = controladoraMedicos.ListarMedicosConUsuario();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.Telefono.ToString().Contains(filtroTelefono));
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(m => m.Usuario != null && m.Usuario.EstadoId == filtroEstado);
            }

            var listaAplanada = resultados.Select(m => new
            {
                MedicoId = m.PersonaId,
                Usuario = m.Usuario != null ? m.Usuario.NombreUsuario : "",
                Nombre = m.Usuario != null ? m.Usuario.Nombre : "",
                Apellido = m.Usuario != null ? m.Usuario.Apellido : "",
                Telefono = m.Usuario != null ? m.Usuario.Telefono : 0,
                Email = m.Usuario != null ? m.Usuario.Mail : "",
                Estado = (m.Usuario != null && m.Usuario.Estado != null) ? m.Usuario.Estado.Nombre : "Sin Estado"
            }).ToList();

            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = listaAplanada;

        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (medicoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un médico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtMatricula.Text) || clbEspecialidades.CheckedItems.Count == 0)
                {
                    MessageBox.Show("Recuerde completar el campo y seleccionar al menos una especialidad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idMedicoActual = medicoSeleccionado.MedicoId;

                int matricula = int.Parse(txtMatricula.Text);

                List<int> idsEspecialidades = new List<int>();

                foreach (var item in clbEspecialidades.CheckedItems)
                {
                    Especialidad especialidadTildada = (Especialidad)item;
                    idsEspecialidades.Add(especialidadTildada.EspecialidadId);
                }

                controladoraMedicos.RegistrarDatos(idMedicoActual, matricula, idsEspecialidades);
                MessageBox.Show("Datos profesionales guardados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void dgvMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvMedicos.Rows[e.RowIndex].DataBoundItem;

                int idSeleccionado = filaOculta.MedicoId;
                medicoSeleccionado = controladoraMedicos.BuscarMedicoPorId(idSeleccionado);

                if (medicoSeleccionado == null) return;

                txtNombre.Text = medicoSeleccionado.Usuario.Nombre;
                txtApellido.Text = medicoSeleccionado.Usuario.Apellido;
                txtUsuario.Text = medicoSeleccionado.Usuario.NombreUsuario;
                txtMail.Text = medicoSeleccionado.Usuario.Mail;
                txtTelefono.Text = medicoSeleccionado.Usuario.Telefono.ToString();
                cmbEstado.SelectedValue = medicoSeleccionado.Usuario.EstadoId;
                lblUsuarioMedicoSeleccionado.Text = medicoSeleccionado.Usuario.NombreUsuario;

                if (medicoSeleccionado.Matricula != 0)
                {
                    txtMatricula.Text = medicoSeleccionado.Matricula.ToString();

                    for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                    {
                        Especialidad especialidad = (Especialidad)clbEspecialidades.Items[i];

                        bool laTiene = medicoSeleccionado.Especialidades.Any(espMedico => espMedico.EspecialidadId == especialidad.EspecialidadId);
                        clbEspecialidades.SetItemChecked(i, laTiene);
                    }
                }
                else
                {
                    txtMatricula.Clear();

                    for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                    {
                        clbEspecialidades.SetItemChecked(i, false);
                    }
                }
            }
        }
    }
}
