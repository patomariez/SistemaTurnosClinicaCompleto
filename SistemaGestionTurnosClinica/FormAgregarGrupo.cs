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
    public partial class FormAgregarGrupo : Form
    {
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public ControladoraAcciones controladoraAcciones = new ControladoraAcciones();
        public ControladoraFormularios controladoraFormularios = new ControladoraFormularios();
        public ControladoraModulos controladoraModulos = new ControladoraModulos();

        public FormAgregarGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void RefrescarGrilla()
        {
            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Modulo",
                HeaderText = "Módulo"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Formulario",
                HeaderText = "Formulario"
            });

            dgvAcciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = controladoraAcciones.ListarAcciones();
        }

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = controladoraModulos.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = controladoraAcciones.ListarAcciones();

            if (cmbModulo.SelectedIndex >= 0)
            {
                int filtroModulo = Convert.ToInt32(cmbModulo.SelectedValue);
                var formulariosModulo = controladoraFormularios.ListarFormulariosPorModulo(filtroModulo);
                List<int> idsFormularios = formulariosModulo.Select(f => f.FormularioId).ToList();
                resultados = resultados.Where(a => idsFormularios.Contains(a.FormularioId));
            }

            if (cmbFormulario.SelectedIndex >= 0)
            {
                int filtroFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);
                resultados = resultados.Where(a => a.FormularioId == filtroFormulario);
            }

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescripcion.Text))
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nombreRepetido = controladoraGrupos.ListarGrupos().Any(g => g.Nombre == txtNombre.Text);

                if (nombreRepetido)
                {
                    MessageBox.Show("Ya existe un grupo con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;

                List<int> idsAccionesSeleccionadas = new List<int>();

                foreach (DataGridViewRow fila in dgvAcciones.Rows)
                {
                    object valorCelda = fila.Cells["Estado"].Value;

                    bool estaTildado = Convert.ToBoolean(valorCelda);

                    if (estaTildado)
                    {
                        Accion accion = (Accion)fila.DataBoundItem;
                        idsAccionesSeleccionadas.Add(accion.AccionId);
                    }
                }

                List<int> idsSubgrupos = new List<int>();

                controladoraGrupos.AgregarGrupo(nombre, descripcion, idsAccionesSeleccionadas, idsSubgrupos);
                MessageBox.Show("Grupo agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbFormulario.DataSource = null;
            var idModulo = Convert.ToInt32(cmbModulo.SelectedValue);
            cmbFormulario.DataSource = controladoraFormularios.ListarFormulariosPorModulo(idModulo);
            cmbFormulario.DisplayMember = "Nombre";
            cmbFormulario.ValueMember = "FormularioId";
        }
    }
}
