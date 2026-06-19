using Entidades.Seguridad;
using Entidades.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vista;

namespace SistemaGestionTurnosClinica
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMenuPrincipal(this);
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            AplicarSeguridad();
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool puedeCrear = usuario.TieneAcceso("Form Crear Turno Admin") || usuario.TieneAcceso("Form Crear Turno Paciente");
            bool puedeReprogramar = usuario.TieneAcceso("Form Reprogramar Turno Admin") || usuario.TieneAcceso("Form Reprogramar Turno Paciente");
            bool puedeCancelar = usuario.TieneAcceso("Form Cancelar Turno Admin") || usuario.TieneAcceso("Form Cancelar Turno Paciente");

            crearToolStripMenuItem.Visible = puedeCrear;
            reprogramarToolStripMenuItem.Visible = puedeReprogramar;
            eliminarToolStripMenuItem8.Visible = puedeCancelar;

            if (puedeCrear || puedeReprogramar || puedeCancelar)
            {
                turnosToolStripMenuItem.Visible = true;
            }

            bool puedeModificarPaciente = usuario.TieneAcceso("Form Gestionar Datos Paciente Admin") || usuario.TieneAcceso("Form Gestionar Datos Paciente Paciente");
            modificarDatosToolStripMenuItem1.Visible = puedeModificarPaciente;

            if (puedeModificarPaciente)
            {
                pacientesToolStripMenuItem.Visible = true;
            }

            bool puedeModificarMedico = usuario.TieneAcceso("Form Gestionar Datos Médico Admin") || usuario.TieneAcceso("Form Gestionar Datos Médico Médico");
            modificarDatosToolStripMenuItem.Visible = puedeModificarMedico;

            if (puedeModificarMedico)
            {
                médicosToolStripMenuItem.Visible = true;
            }
        }

        private void AplicarSeguridad()
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            if (usuario == null) return;

            foreach (ToolStripItem menuPrincipal in menuStrip1.Items)
            {
                if (menuPrincipal is ToolStripMenuItem menuDesplegable)
                {
                    bool tieneAlMenosUnaOpcionVisible = false;

                    foreach (ToolStripItem subOpcion in menuDesplegable.DropDownItems)
                    {
                        if (subOpcion is ToolStripSeparator) continue;

                        bool opcionHabilitada = false;

                        if (subOpcion.Tag != null && !string.IsNullOrWhiteSpace(subOpcion.Tag.ToString()))
                        {
                            string nombrePermiso = subOpcion.Tag.ToString().Trim();
                            opcionHabilitada = usuario.TieneAcceso(nombrePermiso);
                        }

                        subOpcion.Visible = opcionHabilitada;

                        if (opcionHabilitada)
                        {
                            tieneAlMenosUnaOpcionVisible = true;
                        }
                    }

                    menuDesplegable.Visible = tieneAlMenosUnaOpcionVisible;
                }
            }
        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioAgregarUsuario = new FormAgregarUsuario();
            formularioAgregarUsuario.ShowDialog();
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioModificarUsuario = new FormModificarUsuario();
            formularioModificarUsuario.ShowDialog();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioEliminarUsuario = new FormEliminarUsuario();
            formularioEliminarUsuario.ShowDialog();
        }

        private void gestionarGruposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioGestionarGruposUsuario = new FormGestionarGruposUsuario();
            formularioGestionarGruposUsuario.ShowDialog();
        }

        private void gestionarAccionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioGestionarAccionesUsuario = new FormGestionarAccionesUsuario();
            formularioGestionarAccionesUsuario.ShowDialog();
        }

        private void agregarToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            var formularioAgregarGrupo = new FormAgregarGrupo();
            formularioAgregarGrupo.ShowDialog();
        }

        private void modificarToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            var formularioModificarGrupo = new FormModificarGrupos();
            formularioModificarGrupo.ShowDialog();
        }

        private void eliminarToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            var formularioEliminarGrupo = new FormEliminarGrupo();
            formularioEliminarGrupo.ShowDialog();
        }

        private void agregarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var formularioAgregarEspecialidad = new FormAgregarEspecialidad();
            formularioAgregarEspecialidad.ShowDialog();
        }

        private void modificarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var formularioModificarEspecialidad = new FormModificarEspecialidad();
            formularioModificarEspecialidad.ShowDialog();
        }

        private void eliminarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var formularioEliminarEspecialidad = new FormEliminarEspecialidad();
            formularioEliminarEspecialidad.ShowDialog();
        }

        private void agregarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var formularioAgregarEmpresaOS = new FormAgregarEmpresaObraSocial();
            formularioAgregarEmpresaOS.ShowDialog();
        }

        private void modificarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var formularioModificarEmpresaOS = new FormModificarEmpresaObraSocial();
            formularioModificarEmpresaOS.ShowDialog();
        }

        private void eliminarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var formularioEliminarEmpresaOS = new FormEliminarEmpresaObraSocial();
            formularioEliminarEmpresaOS.ShowDialog();
        }

        private void agregarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var formularioAgregarPlanOS = new FormAgregarPlanObraSocial();
            formularioAgregarPlanOS.ShowDialog();
        }

        private void modificarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var formularioModificarPlanOS = new FormModificarPlanObraSocial();
            formularioModificarPlanOS.ShowDialog();
        }

        private void eliminarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var formularioEliminarPlanOS = new FormEliminarPlanObraSocial();
            formularioEliminarPlanOS.ShowDialog();
        }

        private void agregarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var formularioAgregarTS = new FormAgregarTipoSanguineo();
            formularioAgregarTS.ShowDialog();
        }

        private void modificarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var formularioModificarTS = new FormModificarTipoSanguineo();
            formularioModificarTS.ShowDialog();
        }

        private void eliminarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var formularioEliminarTS = new FormEliminarTipoSanguineo();
            formularioEliminarTS.ShowDialog();
        }

        private void agregarToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            var formularioAgregarAcciones = new FormAgregarAccion();
            formularioAgregarAcciones.ShowDialog();
        }

        private void modificarToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            var formularioModificarAcciones = new FormModificarAcciones();
            formularioModificarAcciones.ShowDialog();
        }

        private void eliminarToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            var formularioEliminarAcciones = new FormEliminarAcciones();
            formularioEliminarAcciones.ShowDialog();
        }

        private void asignarAUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioAsignarAcciones = new FormGestionarAccionesUsuario();
            formularioAsignarAcciones.ShowDialog();
        }

        private void modificarDatosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool esAdmin = usuario.TieneAcceso("Form Gestionar Datos Paciente Admin");
            bool esPaciente = usuario.TieneAcceso("Form Gestionar Datos Paciente Paciente");

            if (esAdmin && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene permisos para gestionar datos de pacientes y sus propios datos de paciente.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRACIÓN?\n" +
                    "(Seleccione 'Sí' para la datos ajenos, o 'No' para sus datos)",
                    "Selección de Modo",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    var formularioAdmin = new FormGestionarDatosPacienteVISTASUPERIOR();
                    formularioAdmin.ShowDialog();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormGestionarMisDatosPaciente();
                    formularioPaciente.ShowDialog();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormGestionarDatosPacienteVISTASUPERIOR();
                formularioAdmin.ShowDialog();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormGestionarMisDatosPaciente();
                formularioPaciente.ShowDialog();
            }
        }

        private void consultarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var formularioConsultarPacientes = new FormConsultarPacientes();
            formularioConsultarPacientes.ShowDialog();
        }

        private void modificarDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool esAdmin = usuario.TieneAcceso("Form Gestionar Datos Médico Admin");
            bool esPaciente = usuario.TieneAcceso("Form Gestionar Datos Médico Paciente");

            if (esAdmin && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene permisos para gestionar datos de médicos y sus propios datos de médico.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRACIÓN?\n" +
                    "(Seleccione 'Sí' para la datos ajenos, o 'No' para sus datos)",
                    "Selección de Modo",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    var formularioAdmin = new FormRegistrarDatosMedico();
                    formularioAdmin.ShowDialog();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormGestionarMisDatosMédico();
                    formularioPaciente.ShowDialog();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormRegistrarDatosMedico();
                formularioAdmin.ShowDialog();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormGestionarMisDatosMédico();
                formularioPaciente.ShowDialog();
            }
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioConsultarMedicos = new FormConsultarMédicos();
            formularioConsultarMedicos.ShowDialog();
        }

        private void registrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioRegistrarHA = new FormGestionarHorarios();
            formularioRegistrarHA.ShowDialog();
        }

        private void modificarToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formularioModificarHA = new FormModificarHorarioAtencion();
            formularioModificarHA.ShowDialog();
        }

        private void eliminarToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formularioEliminarHA = new FormEliminarHorarioAtencion();
            formularioEliminarHA.ShowDialog();
        }

        private void consultarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var formularioConsultarHA = new FormConsultarHorariosAtencion();
            formularioConsultarHA.ShowDialog();
        }

        private void crearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool esAdmin = usuario.TieneAcceso("Form Crear Turno Admin");
            bool esPaciente = usuario.TieneAcceso("Form Crear Turno Paciente");

            if (esAdmin && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene permisos para gestionar turnos de la clínica y sus propios turnos.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRACIÓN?\n" +
                    "(Seleccione 'Sí' para la agenda clínica, o 'No' para su perfil personal)",
                    "Selección de Modo",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    var formularioAdmin = new FormRegistrarTurnoPaciente();
                    formularioAdmin.ShowDialog();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormRegistrarTurno();
                    formularioPaciente.ShowDialog();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormRegistrarTurnoPaciente();
                formularioAdmin.ShowDialog();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormRegistrarTurno();
                formularioPaciente.ShowDialog();
            }
        }

        private void reprogramarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool esAdmin = usuario.TieneAcceso("Form Reprogramar Turno Admin");
            bool esPaciente = usuario.TieneAcceso("Form Reprogramar Turno Paciente");

            if (esAdmin && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene permisos para gestionar turnos de la clínica y sus propios turnos.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRACIÓN?\n" +
                    "(Seleccione 'Sí' para la agenda clínica, o 'No' para su perfil personal)",
                    "Selección de Modo",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    var formularioAdmin = new FormTurnosPacientes();
                    formularioAdmin.ShowDialog();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormMisTurnos();
                    formularioPaciente.ShowDialog();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormTurnosPacientes();
                formularioAdmin.ShowDialog();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormMisTurnos();
                formularioPaciente.ShowDialog();
            }
        }

        private void eliminarToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            bool esAdmin = usuario.TieneAcceso("Form Cancelar Turno Admin");
            bool esPaciente = usuario.TieneAcceso("Form Cancelar Turno Paciente");

            if (esAdmin && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene permisos para gestionar turnos de la clínica y sus propios turnos.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRACIÓN?\n" +
                    "(Seleccione 'Sí' para la agenda clínica, o 'No' para su perfil personal)",
                    "Selección de Modo",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    var formularioAdmin = new FormCancelarTurnoPaciente();
                    formularioAdmin.ShowDialog();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormCancelarTurno();

                    formularioPaciente.ShowDialog();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormCancelarTurnoPaciente();
                formularioAdmin.ShowDialog();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormCancelarTurno();

                formularioPaciente.ShowDialog();
            }
        }

        private void consultarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var formularioConsultarTurnos = new FormConsultarTurnos();
            formularioConsultarTurnos.ShowDialog();
        }

        private void consultarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var formularioConsultarAgenda = new FormAgendaMedica();
            formularioConsultarAgenda.ShowDialog();
        }

        private void btnMiPerfil_Click(object sender, EventArgs e)
        {
            var formularioMiPerfil = new FormMiPerfil();
            formularioMiPerfil.ShowDialog();
        }

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            var formularioCambiarContraseña = new FormCambiarContraseña();
            formularioCambiarContraseña.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Sesion.Instancia.CerrarSesion();
            this.Close();
        }
    }
}
