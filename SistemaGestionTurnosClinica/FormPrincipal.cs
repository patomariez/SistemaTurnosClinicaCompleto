using Entidades.Seguridad;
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
            bool esAdministrador = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Administrador");
            bool esPaciente = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Paciente");

            if (esAdministrador && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene asignados los perfiles de Administrador y Paciente.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRADOR?\n" +
                    "(Seleccione 'Sí' para modo Administrador, o 'No' para su perfil personal de Paciente)",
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
            else if (esAdministrador)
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
            bool esAdministrador = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Administrador");
            bool esMedico = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Medico");

            if (esAdministrador && esMedico)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene asignados los perfiles de Administrador y Médico.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRADOR?\n" +
                    "(Seleccione 'Sí' para modo Administrador, o 'No' para su perfil personal de Médico)",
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
                    var formularioMedico = new FormGestionarMisDatosMédico();
                    formularioMedico.ShowDialog();
                }
            }
            else if (esAdministrador)
            {
                var formularioAdmin = new FormRegistrarDatosMedico();
                formularioAdmin.ShowDialog();
            }
            else if (esMedico)
            {
                var formularioMedico = new FormGestionarMisDatosMédico();
                formularioMedico.ShowDialog();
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
            bool esAdministradorORecepcionista = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Administrador" || g.Nombre == "Recepcionista");
            bool esPaciente = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Paciente");

            if (esAdministradorORecepcionista && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene asignados los perfiles de Administrador/Recepcionista y Paciente.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRADOR?\n" +
                    "(Seleccione 'Sí' para modo Administrador, o 'No' para su perfil personal de Paciente)",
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
            else if (esAdministradorORecepcionista)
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
            bool esAdministradorORecepcionista = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Administrador" || g.Nombre == "Recepcionista");
            bool esPaciente = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Paciente");

            if (esAdministradorORecepcionista && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene asignados los perfiles de Administrador/Recepcionista y Paciente.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRADOR?\n" +
                    "(Seleccione 'Sí' para modo Administrador, o 'No' para su perfil personal de Paciente)",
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
            else if (esAdministradorORecepcionista)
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
            bool esAdministradorORecepcionista = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Administrador" || g.Nombre == "Recepcionista");
            bool esPaciente = Sesion.Instancia.UsuarioLogueado.Grupos.Any(g => g.Nombre == "Paciente");

            if (esAdministradorORecepcionista && esPaciente)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Su cuenta tiene asignados los perfiles de Administrador/Recepcionista y Paciente.\n\n" +
                    "¿Desea ingresar en modo ADMINISTRADOR?\n" +
                    "(Seleccione 'Sí' para modo Administrador, o 'No' para su perfil personal de Paciente)",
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
            else if (esAdministradorORecepcionista)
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

        private void marcarAsistenciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioAsistencia = new FormAsistenciaTurnos();
            formularioAsistencia.ShowDialog();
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
