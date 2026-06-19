using Controladora;
using Entidades.Core;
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
    public partial class FormAgendaMedica : Form
    {
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        public Turno turnoSeleccionado;
        int idMedico = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormAgendaMedica()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgendaMedica_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Now;
        }

        public void RefrescarGrilla(int idMedico, DateTime fechaElegida)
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
                DataPropertyName = "Paciente",
                HeaderText = "Paciente"
            });
            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });
            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            var datosParaGrilla = controladoraTurnos.ObtenerAgendaPorFecha(idMedico, fechaElegida).Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Paciente = t.Paciente.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre,
                Estado = t.EstadoTurno.Nombre,
            }).ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = datosParaGrilla;
            dgvTurnos.Columns["TurnoId"].Visible = false;

        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            RefrescarGrilla(idMedico, DateTime.Today);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la agenda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMarcarAtendido_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                controladoraTurnos.MarcarAsistencia(turnoSeleccionado.TurnoId, true);

                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnMarcarAusente_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                controladoraTurnos.MarcarAsistencia(turnoSeleccionado.TurnoId, false);

                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                turnoSeleccionado = (Turno)dgvTurnos.Rows[e.RowIndex].DataBoundItem;
            }
        }
    }
}
