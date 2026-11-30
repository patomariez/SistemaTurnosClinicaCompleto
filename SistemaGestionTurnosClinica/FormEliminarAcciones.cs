using Controladora;
using Entidades.Seguridad;
using SistemaGestionTurnosClinica;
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

namespace Vista
{
    public partial class FormEliminarAcciones : Form
    {
        public Accion accionSeleccionada;

        private List<Accion> accionesActuales = new List<Accion>();
        private int paginaActual = 1;
        private const int tamañoPagina = 8;

        public FormEliminarAcciones()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarAcciones_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear();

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
                Name = "Formulario",
                DataPropertyName = "Formulario",
                HeaderText = "Formulario"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Modulo",
                HeaderText = "Módulo"
            });

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = ControladoraAcciones.Instancia.ListarAcciones();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = ControladoraAcciones.Instancia.ListarAcciones();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim();
                resultados = resultados.Where(a => a.Nombre.Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                string filtroDescripcion = txtDescripcion.Text.Trim().ToLower();
                resultados = resultados.Where(a => a.Descripcion.ToLower().Contains(filtroDescripcion));
            }

            if (cmbModulo.SelectedIndex >= 0)
            {
                int filtroModulo = Convert.ToInt32(cmbModulo.SelectedValue);
                resultados = resultados.Where(a => a.Formulario.Modulo.ModuloId == filtroModulo);
            }

            if (cmbFormulario.SelectedIndex >= 0)
            {
                int filtroFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);
                resultados = resultados.Where(a => a.Formulario.FormularioId == filtroFormulario);
            }

            accionesActuales = resultados.ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            cmbFormulario.DataSource = null;
            cmbModulo.SelectedIndex = -1;
            accionSeleccionada = null;

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (accionSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una acción para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]{3,80}$"))
                    {
                        MessageBox.Show("Ingrese un nombre válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || !Regex.IsMatch(txtDescripcion.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,:;]{3,150}$"))
                    {
                        MessageBox.Show("Ingrese una descripción válida", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDescripcion.Focus();
                        return;
                    }

                    if (cmbFormulario.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde seleccionar un módulo y un formulario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmbFormulario.Focus();
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar la acción {accionSeleccionada.Nombre} del formulario {accionSeleccionada.Formulario.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        ControladoraAcciones.Instancia.EliminarAccion(accionSeleccionada.AccionId);
                        MessageBox.Show("Acción eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtDescripcion.Clear();
                        cmbFormulario.SelectedIndex = -1;
                        cmbModulo.SelectedIndex = -1;
                        accionSeleccionada = null;

                        accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
                        paginaActual = 1;
                        MostrarPagina();
                    }
                }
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

        private void dgvAcciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accion)
            {
                accionSeleccionada = accion;

                txtNombre.Text = accionSeleccionada.Nombre;
                txtDescripcion.Text = accionSeleccionada.Descripcion;
                cmbModulo.SelectedValue = accionSeleccionada.Formulario.ModuloId;
                cmbFormulario.SelectedValue = accionSeleccionada.FormularioId;
            }
        }

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedValue is int idModulo)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(idModulo);
                cmbFormulario.SelectedIndex = -1;
            }
        }

        private void dgvAcciones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accion)
            {
                if (dgvAcciones.Columns[e.ColumnIndex].Name == "Formulario")
                {
                    e.Value = accion.Formulario?.Nombre;
                    e.FormattingApplied = true;
                }
                else if (dgvAcciones.Columns[e.ColumnIndex].Name == "Modulo")
                {
                    e.Value = accion.Formulario?.Modulo?.Nombre;
                    e.FormattingApplied = true;
                }
            }
        }

        private void MostrarPagina()
        {
            int totalRegistros = accionesActuales.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamañoPagina);
            if (totalPaginas == 0) totalPaginas = 1;

            if (paginaActual > totalPaginas) paginaActual = totalPaginas;
            if (paginaActual < 1) paginaActual = 1;

            var pagina = accionesActuales
                .Skip((paginaActual - 1) * tamañoPagina)
                .Take(tamañoPagina)
                .ToList();

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = pagina;

            lblPaginacion.Text = $"Página {paginaActual} / {totalPaginas}";
            btnAnterior.Enabled = paginaActual > 1;
            btnSiguiente.Enabled = paginaActual < totalPaginas;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            int totalPaginas = (int)Math.Ceiling((double)accionesActuales.Count / tamañoPagina);
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                MostrarPagina();
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                MostrarPagina();
            }
        }
    }
}
