using Controladora;
using Entidades.Seguridad;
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
    public partial class FormGestionarGruposUsuario : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public Usuario usuarioSeleccionado;

        public FormGestionarGruposUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarGruposUsuario_Load(object sender, EventArgs e)
        {
            clbGrupos.DataSource = controladoraGrupos.ListarGrupos();
            clbGrupos.DisplayMember = "Nombre";
            clbGrupos.ValueMember = "GrupoId";

            // 2. Llenamos la grilla
            RefrescarGrilla();
        }

        private void MarcarGruposDelUsuario()
        {
            for (int i = 0; i < clbGrupos.Items.Count; i++)
            {
                clbGrupos.SetItemChecked(i, false);
            }

            if (usuarioSeleccionado != null && usuarioSeleccionado.Grupos != null)
            {
                for (int i = 0; i < clbGrupos.Items.Count; i++)
                {
                    Grupo grupoEnLista = (Grupo)clbGrupos.Items[i];

                    bool asignado = usuarioSeleccionado.Grupos.Any(g => g.GrupoId == grupoEnLista.GrupoId);

                    if (asignado)
                    {
                        clbGrupos.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void RefrescarGrilla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreUsuario",
                HeaderText = "Usuario"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Apellido",
                HeaderText = "Apellido"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Grupos",
                HeaderText = "Grupos"
            });

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = controladoraUsuarios.ListarUsuarios();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un usuario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<int> idsGruposSeleccionados = new List<int>();

                foreach (var item in clbGrupos.CheckedItems)
                {
                    Grupo grupo = (Grupo)item;
                    idsGruposSeleccionados.Add(grupo.GrupoId);
                }

                controladoraUsuarios.GuardarGruposUsuario(usuarioSeleccionado.UsuarioId, idsGruposSeleccionados);

                MessageBox.Show("Grupos actualizados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Usuario> resultados = controladoraUsuarios.ListarUsuarios();

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim();
                resultados = resultados.Where(u => u.NombreUsuario.Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.Apellido.ToLower().Contains(filtroApellido));
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(u => u.EstadoId == filtroEstado);
            }

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();

        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Como arreglamos el Repositorio, este usuarioSeleccionado AHORA SÍ trae sus grupos
                usuarioSeleccionado = (Usuario)dgvUsuarios.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoId;

                // ¡CLAVE! Llamamos a la función que pinta los tildes
                MarcarGruposDelUsuario();
            }
        }
    }
}
