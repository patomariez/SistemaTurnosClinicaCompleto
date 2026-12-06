using Controladora;
using Entidades.Personas;
using Entidades.Seguridad;
using Entidades.Servicios;
using Microsoft.Identity.Client;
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
        private bool cerrandoDesdeBoton = false;

        public FormPrincipal()
        {
            InitializeComponent();

            // Agrupo usuarios, grupos y acciones en seguridad
            seguridadToolStripMenuItem.DropDownItems.Insert(0, accionesToolStripMenuItem);
            seguridadToolStripMenuItem.DropDownItems.Insert(0, gruposToolStripMenuItem);
            seguridadToolStripMenuItem.DropDownItems.Insert(0, usuariosToolStripMenuItem);

            // Agrupo especialidades, obras sociales y tipo sanguíneo en parámetros
            parámetrosToolStripMenuItem.DropDownItems.Insert(0, tipoSanguíneoToolStripMenuItem);
            parámetrosToolStripMenuItem.DropDownItems.Insert(0, obrasSocialesToolStripMenuItem);
            parámetrosToolStripMenuItem.DropDownItems.Insert(0, especialidadesToolStripMenuItem);

            // Agrego horarios de atención a médicos
            médicosToolStripMenuItem.DropDownItems.Add(horariosDeAtenciónToolStripMenuItem);

            // Muevo seguridad y parámetros al principio
            menuStrip1.Items.Insert(0, parámetrosToolStripMenuItem);
            menuStrip1.Items.Insert(0, seguridadToolStripMenuItem);

            GestorDeEstilo.AplicarEstiloMenuPrincipal(this);
        }

        private async void FormPrincipal_Load(object sender, EventArgs e)
        {
            CargarDatosBienvenida();
            AplicarSeguridad();

            var usuario = Sesion.Instancia.UsuarioLogueado; 
            if (usuario != null)
            {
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

            // Llamada para cancelar turnos cuando falte menos de 24 horas
            await ControladoraTurnos.Instancia.CancelarTurnosNoConfirmadosAsync();

            timerVencimiento.Interval = 300000; // 5 Minutos
            timerVencimiento.Start();
        }

        private void CargarDatosBienvenida()
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            if (usuario != null)
            {
                lblBienvenida.Text = $"¡Hola, {usuario.Nombre}!";

                var nombresGrupos = usuario.Permisos.OfType<Grupo>().Select(g => g.Nombre).Distinct().ToList();

                string textoGrupos = nombresGrupos.Any() ? string.Join(", ", nombresGrupos) : "Permisos Individuales";

                lblUsuario.Text = $"Usuario: {usuario.Nombre} {usuario.Apellido}";
                lblGrupos.Text = $"Grupos: {textoGrupos}";
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

                var paciente = ControladoraPacientes.Instancia.BuscarPacientePorIdUsuario(usuario.UsuarioId);
                if (paciente != null)
                {
                    pnlProximoTurno.Visible = true;
                    lblTitulo.Text = "PRÓXIMO TURNO AGENDADO";

                    var hoy = DateOnly.FromDateTime(DateTime.Now);
                    var horaActual = TimeOnly.FromDateTime(DateTime.Now);

                    var proximoTurno = ControladoraTurnos.Instancia
                            .ListarTurnosPendientesPorPaciente(paciente.PersonaId)
                            .Where(t => (t.Fecha > hoy || (t.Fecha == hoy && t.Hora >= horaActual))
                                        && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2))
                            .OrderBy(t => t.Fecha)
                            .ThenBy(t => t.Hora)
                            .FirstOrDefault();

                    if (proximoTurno != null)
                    {
                        lblDetalleTurno.Text = $"Fecha: {proximoTurno.Fecha:dd/MM/yyyy} - {proximoTurno.Hora:HH:mm} hs\n" +
                                               $"Profesional: Dr/a. {proximoTurno.Medico.Usuario.Apellido}, {proximoTurno.Medico.Usuario.Nombre}\n" +
                                               $"Especialidad: {proximoTurno.Especialidad.Nombre}  |  Estado: {proximoTurno.EstadoTurno.Nombre}";
                    }
                    else
                    {
                        lblDetalleTurno.Text = "No tenés turnos próximos agendados.\nPodés solicitar uno desde el menú superior 'Turnos'.";
                    }
                }
                else
                {
                    pnlProximoTurno.Visible = false;
                }
            }
        }

        private void AplicarSeguridad()
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;
            if (usuario == null) return;

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuPrincipal)
                {
                    EvaluarPermisosRecursivo(menuPrincipal, usuario);
                }
            }
        }

        private bool EvaluarPermisosRecursivo(ToolStripMenuItem menuItem, Usuario usuario)
        {
            bool esVisible = false;
            bool tieneTag = menuItem.Tag != null && !string.IsNullOrWhiteSpace(menuItem.Tag.ToString());

            if (tieneTag)
            {
                string nombrePermiso = menuItem.Tag.ToString().Trim();
                esVisible = usuario.TieneAcceso(nombrePermiso);
            }

            bool tieneHijosVisibles = false;

            if (menuItem.HasDropDownItems)
            {
                foreach (ToolStripItem subOpcion in menuItem.DropDownItems)
                {
                    if (subOpcion is ToolStripSeparator) continue;

                    if (subOpcion is ToolStripMenuItem hijoMenu)
                    {
                        if (EvaluarPermisosRecursivo(hijoMenu, usuario))
                        {
                            tieneHijosVisibles = true;
                        }
                    }
                }

                // El módulo se muestra si tiene al menos una acción hija
                if (!tieneTag)
                {
                    esVisible = tieneHijosVisibles;
                }
            }

            menuItem.Visible = esVisible;

            return esVisible;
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
            bool esPaciente = usuario.TieneAcceso("Form Gestionar Datos Médico Médico");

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
            cerrandoDesdeBoton = true;
            ControladoraUsuarios.Instancia.CerrarSesion();
            timerVencimiento.Stop();
            this.Close();
        }

        private void agregarToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formularioAgregarModulo = new FormAgregarModulo();
            formularioAgregarModulo.ShowDialog();
        }

        private void modificarToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            var formularioModificarModulo = new FormModificarModulo();
            formularioModificarModulo.ShowDialog();
        }

        private void eliminarToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            var formularioEliminarModulo = new FormEliminarModulo();
            formularioEliminarModulo.ShowDialog();
        }

        private void agregarToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            var formularioAgregarFormulario = new FormAgregarFormulario();
            formularioAgregarFormulario.ShowDialog();
        }

        private void modificarToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            var formularioModificarFormulario = new FormModificarFormulario();
            formularioModificarFormulario.ShowDialog();
        }

        private void eliminarToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            var formularioEliminarFormulario = new FormEliminarFormulario();
            formularioEliminarFormulario.ShowDialog();
        }

        private void agregarToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            var formularioAgregarTipo = new FormAgregarTipoMovimiento();
            formularioAgregarTipo.ShowDialog();
        }

        private void modificarToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            var formularioModificarTipo = new FormModificarTipoMovimiento();
            formularioModificarTipo.ShowDialog();
        }

        private void eliminarToolStripMenuItem11_Click(object sender, EventArgs e)
        {
            var formularioEliminarTipo = new FormEliminarTipoMovimiento();
            formularioEliminarTipo.ShowDialog();
        }

        private void agregarToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoTurno = new FormAgregarEstadoTurno();
            formularioAgregarEstadoTurno.ShowDialog();
        }

        private void modificarToolStripMenuItem11_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoTurno = new FormModificarEstadoTurno();
            formularioModificarEstadoTurno.ShowDialog();
        }

        private void eliminarToolStripMenuItem12_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoTurno = new FormEliminarEstadoTurno();
            formularioEliminarEstadoTurno.ShowDialog();
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioReportes = new FormReportes();
            formularioReportes.ShowDialog();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cerrandoDesdeBoton)
            {
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "Si cierra el programa su sesión se cerrará también\n\n" +
                "¿Desea cerrar el programa de todas formas?\n", "Cierre de sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                ControladoraUsuarios.Instancia.CerrarSesion();
                timerVencimiento.Stop();
            }
            else if (respuesta == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private async void timerVencimiento_Tick(object sender, EventArgs e)
        {
            timerVencimiento.Stop();
            try
            {
                await ControladoraTurnos.Instancia.CancelarTurnosNoConfirmadosAsync();
            }
            finally
            {
                timerVencimiento.Start();
            }
        }

        private void agregarToolStripMenuItem11_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoUsuario = new FormAgregarEstadoUsuario();
            formularioAgregarEstadoUsuario.ShowDialog();
        }

        private void modificarToolStripMenuItem12_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoUsuario = new FormModificarEstadoUsuario();
            formularioModificarEstadoUsuario.ShowDialog();
        }

        private void eliminarToolStripMenuItem13_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoUsuario = new FormEliminarEstadoUsuario();
            formularioEliminarEstadoUsuario.ShowDialog();
        }

        private void agregarToolStripMenuItem12_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoGrupo = new FormAgregarEstadoGrupo();
            formularioAgregarEstadoGrupo.ShowDialog();
        }

        private void modificarToolStripMenuItem13_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoGrupo = new FormModificarEstadoGrupo();
            formularioModificarEstadoGrupo.ShowDialog();
        }

        private void eliminarToolStripMenuItem14_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoGrupo = new FormEliminarEstadoGrupo();
            formularioEliminarEstadoGrupo.ShowDialog();
        }

        private void agregarToolStripMenuItem13_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoEspecialidad = new FormAgregarEstadoEspecialidad();
            formularioAgregarEstadoEspecialidad.ShowDialog();
        }

        private void modificarToolStripMenuItem14_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoEspecialidad = new FormModificarEstadoEspecialidad();
            formularioModificarEstadoEspecialidad.ShowDialog();
        }

        private void eliminarToolStripMenuItem15_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoEspecialidad = new FormEliminarEstadoEspecialidad();
            formularioEliminarEstadoEspecialidad.ShowDialog();
        }
    }
}