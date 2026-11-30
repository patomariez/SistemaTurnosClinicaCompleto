using Controladora;
using Entidades.Parámetros;
using Entidades.Seguridad;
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

namespace SistemaGestionTurnosClinica
{
    public partial class FormModificarEmpresaObraSocial : Form
    {
        public Empresa empresaSeleccionada;

        public FormModificarEmpresaObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarEmpresaObraSocial_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvEmpresas.AutoGenerateColumns = false;
            dgvEmpresas.Columns.Clear();

            dgvEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmpresas.DataSource = null;
            dgvEmpresas.DataSource = ControladoraEmpresas.Instancia.ListarEmpresas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (empresaSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una empresa para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.]{2,60}$"))
                    {
                        MessageBox.Show("Ingrese un nombre de empresa válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    string nombre = txtNombre.Text.Trim();

                    ControladoraEmpresas.Instancia.ModificarEmpresa(empresaSeleccionada.EmpresaId, nombre);
                    MessageBox.Show("Empresa modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    empresaSeleccionada = null;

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

        private void dgvEmpresas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEmpresas.Rows[e.RowIndex].DataBoundItem is Empresa empresa)
            {
                empresaSeleccionada = empresa;
                txtNombre.Text = empresaSeleccionada.Nombre;
            }
        }
    }
}
