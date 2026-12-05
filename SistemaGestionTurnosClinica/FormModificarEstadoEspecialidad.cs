using Controladora;
using Entidades.Core;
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
    public partial class FormModificarEstadoEspecialidad : Form
    {
        private EstadoEspecialidad estadoSeleccionado;

        public FormModificarEstadoEspecialidad()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarEstadoEspecialidad_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (estadoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un estado para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{3,60}$"))
                    {
                        MessageBox.Show("Ingrese un nombre válido (entre 3 y 60 letras, sin números ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    string nombre = txtNombre.Text.Trim();

                    ControladoraEstadosEspecialidad.Instancia.ModificarEstadoEspecialidad(estadoSeleccionado.EstadoEspecialidadId, nombre);
                    MessageBox.Show("Estado de especialidad modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    estadoSeleccionado = null;

                    RefrescarGrilla();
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

        public void RefrescarGrilla()
        {
            dgvEstados.AutoGenerateColumns = false;
            dgvEstados.Columns.Clear();

            dgvEstados.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEstados.DataSource = null;
            dgvEstados.DataSource = ControladoraEstadosEspecialidad.Instancia.ListarEstados();
        }

        private void dgvEstados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEstados.Rows[e.RowIndex].DataBoundItem is EstadoEspecialidad estado)
            {
                estadoSeleccionado = estado;
                txtNombre.Text = estadoSeleccionado.Nombre;
            }
        }
    }
}
