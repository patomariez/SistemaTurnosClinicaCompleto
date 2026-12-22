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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaGestionTurnosClinica
{
    public partial class FormRegistrarDatosMedico : Form
    {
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
            dgvMedicos.AutoGenerateColumns = false;
            dgvMedicos.Columns.Clear();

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
                HeaderText = "Apellido"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = ControladoraMedicos.Instancia.ListarMedicosActivosConUsuario();
        }

        public void CargarCheckedListBox()
        {
            clbEspecialidades.DataSource = null;
            clbEspecialidades.DisplayMember = "Nombre";
            clbEspecialidades.ValueMember = "EspecialidadId";
            clbEspecialidades.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidadesActivas();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Medico> resultados = ControladoraMedicos.Instancia.ListarMedicosActivosConUsuario();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona != null && m.Persona.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona != null && m.Persona.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona?.Usuario != null && m.Persona.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(m => !string.IsNullOrWhiteSpace(m.Persona?.Mail) && m.Persona.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(m => m.Persona != null && m.Persona.Telefono.ToString().Contains(filtroTelefono));
            }

            medicoSeleccionado = null;
            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtMail.Clear();
            txtMatricula.Clear();
            txtTelefono.Clear();
            txtUsuario.Clear();
            lblUsuarioMedicoSeleccionado.Text = "";

            for (int i = 0; i < clbEspecialidades.Items.Count; i++)
            {
                clbEspecialidades.SetItemChecked(i, false);
            }

            medicoSeleccionado = null;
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

                if (medicoSeleccionado.Persona?.UsuarioId == null)
                {
                    MessageBox.Show("El médico seleccionado no tiene un usuario vinculado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatricula.Text) || !Regex.IsMatch(txtMatricula.Text.Trim(), @"^\d{4,9}$"))
                {
                    MessageBox.Show("Ingrese un número de matrícula válido (entre 4 y 9 dígitos numéricos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatricula.Focus();
                    return;
                }

                if (clbEspecialidades.CheckedItems.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar al menos una especialidad", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idUsuarioMedico = medicoSeleccionado.Persona.UsuarioId.Value;

                int matricula = int.Parse(txtMatricula.Text.Trim());

                List<int> idsEspecialidades = new List<int>();

                foreach (var item in clbEspecialidades.CheckedItems)
                {
                    if (item is Especialidad especialidadTildada)
                    {
                        idsEspecialidades.Add(especialidadTildada.EspecialidadId);
                    }
                }

                ControladoraMedicos.Instancia.RegistrarDatos(idUsuarioMedico, matricula, idsEspecialidades);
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
            if (e.RowIndex >= 0 && dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico)
            {
                medicoSeleccionado = medico;

                txtNombre.Text = medicoSeleccionado.Persona?.Nombre ?? "";
                txtApellido.Text = medicoSeleccionado.Persona?.Apellido ?? "";
                txtUsuario.Text = medicoSeleccionado.Persona?.Usuario?.NombreUsuario ?? "";
                txtMail.Text = medicoSeleccionado.Persona?.Mail ?? "";
                txtTelefono.Text = medicoSeleccionado.Persona?.Telefono.ToString() ?? "";
                lblUsuarioMedicoSeleccionado.Text = medicoSeleccionado.Persona?.Usuario?.NombreUsuario ?? "Sin usuario";

                if (medicoSeleccionado.Matricula != 0)
                {
                    txtMatricula.Text = medicoSeleccionado.Matricula.ToString();

                    for (int i = 0; i < clbEspecialidades.Items.Count; i++)
                    {
                        if (clbEspecialidades.Items[i] is Especialidad especialidad)
                        {
                            bool laTiene = medicoSeleccionado.Especialidades.Any(espMedico => espMedico.EspecialidadId == especialidad.EspecialidadId);
                            clbEspecialidades.SetItemChecked(i, laTiene);
                        }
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

        private void dgvMedicos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico && medico.Persona != null)
            {
                switch (dgvMedicos.Columns[e.ColumnIndex].Name)
                {
                    case "Usuario":
                        e.Value = medico.Persona.Usuario?.NombreUsuario;
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = medico.Persona.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = medico.Persona.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Telefono":
                        e.Value = medico.Persona.Telefono.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Email":
                        e.Value = medico.Persona.Mail;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
