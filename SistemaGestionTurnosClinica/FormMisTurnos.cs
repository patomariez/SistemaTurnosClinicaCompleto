using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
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
    public partial class FormMisTurnos : Form
    {
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        public Turno turnoSeleccionado;

        int idPacienteActual = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormMisTurnos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormMisTurnos_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaDesde.MinDate = DateTime.Today;
            dtpFechaHasta.MinDate = DateTime.Today;
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvTurnos.AutoGenerateColumns = false;
            dgvTurnos.Columns.Clear();

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",
                HeaderText = "Fecha"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Hora",
                HeaderText = "Hora"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Medico",
                HeaderText = "Medico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });

            var listaAplanada = controladoraTurnos.ListarTurnos().Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha,
                Hora = t.Hora,
                Medico = t.Medico.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre,
            }).ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = listaAplanada;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<Turno> resultados = controladoraTurnos.ListarTurnos().Where(t => t.PacienteId == idPacienteActual).ToList();

            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                resultados = resultados.Where(t => t.Fecha >= fechaDesde && t.Fecha < fechaHasta);

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = resultados.ToList();
            }
            else
            {
                MessageBox.Show("La fecha 'hasta' debe ser mayor a la fecha 'desde'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void btnReprogramarTurno_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno para reprogramar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                Form formularioReprogramarTurno = new FormReprogramarTurno(turnoSeleccionado);
                formularioReprogramarTurno.ShowDialog();
            }

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvTurnos.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.TurnoId;
                turnoSeleccionado = controladoraTurnos.BuscarTurnoPorId(idSeleccionado);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }
    }
}
