using Controladora;
using Entidades.Personas;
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
    public partial class FormRegistrarTurno : Form
    {
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();

        int idPacienteActual = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        TimeOnly horaSeleccionada;
        int idMedicoSeleccionado;
        int idEspecialidadSeleccionada;

        public FormRegistrarTurno()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarTurno_Load(object sender, EventArgs e)
        {
            dtpFecha.MinDate = DateTime.Today;
            CargarCombobox();
        }

        public void CargarCombobox()
        {
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DataSource = controladoraEspecialidades.ListarEspecialidades();
            cmbEspecialidad.SelectedIndex = -1;

            var listaMedicos = controladoraMedicos.ListarMedicosConUsuario();

            cmbMedico.DataSource = null;
            cmbMedico.DataSource = listaMedicos.Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario.NombreCompleto
            }).ToList();

            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.SelectedIndex = -1;
        }

        private void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                if (horaSeleccionada == null || idMedicoSeleccionado == null || idEspecialidadSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar todos los datos correspondientes", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateOnly fecha = DateOnly.FromDateTime(dtpFecha.Value);

                controladoraTurnos.RegistrarTurno(idPacienteActual, idMedicoSeleccionado, idEspecialidadSeleccionada, fecha, horaSeleccionada);

                MessageBox.Show($"¡Turno reservado con éxito!\n\nFecha: {fecha.ToString("dd/MM/yyyy")}\nHora: {horaSeleccionada.ToString("HH:mm")}",
                                "Turno Confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void dgvHoras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvHoras.Rows[e.RowIndex].DataBoundItem;

                horaSeleccionada = TimeOnly.Parse(filaOculta.Hora);
                idMedicoSeleccionado = filaOculta.MedicoId;
                idEspecialidadSeleccionada = filaOculta.EspecialidadId;
            }
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);


                var listaMedicos = controladoraMedicos.ListarMedicosPorEspecialidad(idEspecialidad);

                cmbMedico.DataSource = null;
                cmbMedico.DataSource = listaMedicos.Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.Usuario.NombreCompleto
                }).ToList();

                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DateOnly fechaElegida = DateOnly.FromDateTime(dtpFecha.Value);

            List<dynamic> listaParaGrilla = new List<dynamic>();

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedico = Convert.ToInt32(cmbMedico.SelectedValue);
                Medico medico = controladoraMedicos.BuscarMedicoPorId(idMedico);

                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                var especialidad = controladoraEspecialidades.BuscarEspecialidadPorId(idEspecialidad);

                var horasDisponibles = controladoraTurnos.ObtenerHorariosDisponibles(idMedico, fechaElegida);

                foreach (var hora in horasDisponibles)
                {
                    listaParaGrilla.Add(new
                    {
                        MedicoId = idMedico,
                        Especialidad = especialidad.Nombre,
                        EspecialidadId = especialidad.EspecialidadId,
                        Medico = medico.Usuario.NombreCompleto,
                        Hora = hora.ToString("HH:mm")
                    });
                }
            }
            else if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                var medicosDeLaEspecialidad = controladoraMedicos.ListarMedicosPorEspecialidad(idEspecialidad);

                foreach (var medico in medicosDeLaEspecialidad)
                {
                    var horasDisponibles = controladoraTurnos.ObtenerHorariosDisponibles(medico.PersonaId, fechaElegida);

                    foreach (var hora in horasDisponibles)
                    {
                        listaParaGrilla.Add(new
                        {
                            MedicoId = medico.PersonaId,
                            EspecialidadId = idEspecialidad,
                            MedicoNombre = medico.Usuario.NombreCompleto,
                            Hora = hora.ToString("HH:mm")
                        });
                    }
                }
            }
            else
            {
                MessageBox.Show("Recuerde seleccionar una especialidad o un médico para buscar turnos", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listaParaGrilla = listaParaGrilla.OrderBy(x => x.Hora).ToList();

            dgvHoras.DataSource = null;
            dgvHoras.DataSource = listaParaGrilla;
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
