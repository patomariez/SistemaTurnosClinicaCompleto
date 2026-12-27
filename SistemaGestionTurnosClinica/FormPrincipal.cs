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

                bool puedeRegistrarHorario = usuario.TieneAcceso("Form Registrar Horario de Atención") || usuario.TieneAcceso("Form Registrar Horarios Admin");
                registrarToolStripMenuItem.Visible = puedeRegistrarHorario;

                if (puedeRegistrarHorario)
                {
                    horariosDeAtenciónToolStripMenuItem.Visible = true;
                }

                bool puedeGestionarHorariosAdmin = usuario.TieneAcceso("Form Gestionar Horarios de Atención Admin");
                bool puedeModificarHorarioMedico = usuario.TieneAcceso("Form Modificar Horario de Atención");
                bool puedeEliminarHorarioMedico = usuario.TieneAcceso("Form Eliminar Horario de Atención");

                gestionarToolStripMenuItem.Visible = puedeGestionarHorariosAdmin;
                modificarToolStripMenuItem7.Visible = puedeModificarHorarioMedico;
                eliminarToolStripMenuItem7.Visible = puedeEliminarHorarioMedico;

                if (puedeGestionarHorariosAdmin || puedeModificarHorarioMedico || puedeEliminarHorarioMedico)
                {
                    horariosDeAtenciónToolStripMenuItem.Visible = true;
                }
            }

            // Llamada para cancelar turnos 
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

            try
            {
                await ControladoraTurnos.Instancia.CancelarTurnosNoConfirmadosAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en barrido inicial de vencimientos: {ex.Message}");
            }
            finally
            {
                timerVencimiento.Interval = (configuracion.IntervaloTimerMinutos * 60000);
                timerVencimiento.Start();
            }
        }

        private void CargarDatosBienvenida()
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;

            if (usuario != null)
            {
                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuario.UsuarioId);

                lblBienvenida.Text = $"¡Hola, {persona?.Nombre ?? usuario.NombreUsuario}!";

                var nombresGrupos = usuario.Permisos.OfType<Grupo>().Select(g => g.Nombre).Distinct().ToList();

                string textoGrupos = "";

                if (nombresGrupos.Any())
                {
                    textoGrupos = string.Join(", ", nombresGrupos);
                }
                else
                {
                    textoGrupos = "Sin Grupos Asignados";
                }

                lblUsuario.Text = $"Usuario: {persona?.NombreCompleto ?? usuario.NombreUsuario}";
                lblGrupos.Text = $"Grupos: {textoGrupos}";
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

                var medico = ControladoraMedicos.Instancia.BuscarMedicoPorIdUsuario(usuario.UsuarioId);
                var paciente = ControladoraPacientes.Instancia.BuscarPacientePorIdUsuario(usuario.UsuarioId);

                if (usuario.TieneAcceso("FormPrincipal.VerResumenTurnos"))
                {
                    pnlProximoTurno.Visible = true;
                    lblTitulo.Text = "RESUMEN OPERATIVO DE HOY";

                    var resumen = ControladoraTurnos.Instancia.ObtenerResumenTurnosHoy();

                    lblFechaHora.Text = $"{resumen.TotalActivos} {(resumen.TotalActivos == 1 ? "turno activo" : "turnos activos")} para hoy";
                    lblMedicoEsp.Text = $"Confirmados: {resumen.Confirmados}  -  Pendientes de confirmación: {resumen.Pendientes}";

                    lblEstado.Visible = true;
                    lblEstado.Text = "CLÍNICA ACTIVA";
                    lblEstado.BackColor = Color.FromArgb(219, 234, 254); // Azul suave
                    lblEstado.ForeColor = Color.FromArgb(30, 64, 175);   // Azul oscuro
                }
                else if (paciente != null)
                {
                    pnlProximoTurno.Visible = true;
                    lblTitulo.Text = "PRÓXIMO TURNO AGENDADO";

                    var proximoTurno = ControladoraTurnos.Instancia.BuscarProximoTurnoPaciente(paciente.PacienteId);

                    if (proximoTurno != null)
                    {
                        lblFechaHora.Text = $"{proximoTurno.Fecha:dd/MM/yyyy} — {proximoTurno.Hora:HH:mm} hs";

                        lblMedicoEsp.Text = $"Dr/a. {proximoTurno.Medico.Persona.Apellido}, {proximoTurno.Medico.Persona.Nombre}  -  {proximoTurno.Especialidad.Nombre}";

                        lblEstado.Visible = true;
                        lblEstado.Text = proximoTurno.EstadoTurno.Nombre.ToUpper();

                        if (proximoTurno.EstadoTurnoId == 2) //Confirmado
                        {
                            lblEstado.BackColor = Color.FromArgb(220, 252, 231); //Verde suave
                            lblEstado.ForeColor = Color.FromArgb(21, 128, 61);   //Verde oscuro
                        }
                        else //Pendiente
                        {
                            lblEstado.BackColor = Color.FromArgb(254, 243, 199); // Amarillo suave
                            lblEstado.ForeColor = Color.FromArgb(180, 83, 9);    // Amarillo oscuro
                        }
                    }
                    else
                    {
                        lblFechaHora.Text = "Sin turnos próximos";
                        lblMedicoEsp.Text = "Podés solicitar un nuevo turno desde el menú 'Turnos'";
                        lblEstado.Visible = false;
                    }
                }
                else if (medico != null)
                {
                    pnlProximoTurno.Visible = true;
                    lblTitulo.Text = "PRÓXIMO PACIENTE CONFIRMADO";

                    var proximoTurno = ControladoraTurnos.Instancia.BuscarProximoTurnoMedico(medico.MedicoId);

                    if (proximoTurno != null)
                    {
                        lblFechaHora.Text = $"{proximoTurno.Fecha:dd/MM/yyyy} — {proximoTurno.Hora:HH:mm} hs";
                        lblMedicoEsp.Text = $"Paciente: {proximoTurno.Paciente.Persona.Apellido}, {proximoTurno.Paciente.Persona.Nombre}  -  {proximoTurno.Especialidad.Nombre}";

                        lblEstado.Visible = true;
                        lblEstado.Text = "CONFIRMADO";
                        lblEstado.BackColor = Color.FromArgb(220, 252, 231);
                        lblEstado.ForeColor = Color.FromArgb(21, 128, 61);
                    }
                    else
                    {
                        lblFechaHora.Text = "Sin turnos confirmados próximos";
                        lblMedicoEsp.Text = "Podés consultar tu agenda completa desde 'Agenda Médica'";
                        lblEstado.Visible = false;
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
            if (usuario == null)
            {
                return;
            }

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
                    if (subOpcion is ToolStripSeparator)
                    {
                        continue;
                    }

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
            CargarDatosBienvenida();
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
            var usuario = Sesion.Instancia.UsuarioLogueado;
            if (usuario == null) return;

            if (usuario.TieneAcceso("Form Registrar Horarios Admin"))
            {
                var formAdmin = new FormRegistrarHorarioAtencionAdmin();
                formAdmin.ShowDialog();
            }
            else
            {
                var formMedico = new FormGestionarHorarios();
                formMedico.ShowDialog();
            }
        }

        private void gestionarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formAdmin = new FormGestionarHorarioAtencionAdmin();
            formAdmin.ShowDialog();
        }

        private void modificarToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formMedico = new FormModificarHorarioAtencion();
            formMedico.ShowDialog();
        }

        private void eliminarToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formMedico = new FormEliminarHorarioAtencion();
            formMedico.ShowDialog();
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
                    CargarDatosBienvenida();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormRegistrarTurno();
                    formularioPaciente.ShowDialog();
                    CargarDatosBienvenida();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormRegistrarTurnoPaciente();
                formularioAdmin.ShowDialog();
                CargarDatosBienvenida();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormRegistrarTurno();
                formularioPaciente.ShowDialog();
                CargarDatosBienvenida();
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
                    CargarDatosBienvenida();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormMisTurnos();
                    formularioPaciente.ShowDialog();
                    CargarDatosBienvenida();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormTurnosPacientes();
                formularioAdmin.ShowDialog();
                CargarDatosBienvenida();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormMisTurnos();
                formularioPaciente.ShowDialog();
                CargarDatosBienvenida();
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
                    CargarDatosBienvenida();
                }
                else if (respuesta == DialogResult.No)
                {
                    var formularioPaciente = new FormCancelarTurno();
                    formularioPaciente.ShowDialog();
                    CargarDatosBienvenida();
                }
            }
            else if (esAdmin)
            {
                var formularioAdmin = new FormCancelarTurnoPaciente();
                formularioAdmin.ShowDialog();
                CargarDatosBienvenida();
            }
            else if (esPaciente)
            {
                var formularioPaciente = new FormCancelarTurno();
                formularioPaciente.ShowDialog();
                CargarDatosBienvenida();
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
            CargarDatosBienvenida();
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
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

            try
            {
                await ControladoraTurnos.Instancia.CancelarTurnosNoConfirmadosAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en timerVencimiento: {ex.Message}");
            }
            finally
            {
                timerVencimiento.Interval = (configuracion.IntervaloTimerMinutos * 60000);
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

        private void agregarToolStripMenuItem14_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoPaciente = new FormAgregarEstadoPaciente();
            formularioAgregarEstadoPaciente.ShowDialog();
        }

        private void modificarToolStripMenuItem15_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoPaciente = new FormModificarEstadoPaciente();
            formularioModificarEstadoPaciente.ShowDialog();
        }

        private void eliminarToolStripMenuItem16_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoPaciente = new FormEliminarEstadoPaciente();
            formularioEliminarEstadoPaciente.ShowDialog();
        }

        private void agregarToolStripMenuItem15_Click(object sender, EventArgs e)
        {
            var formularioAgregarEstadoMedico = new FormAgregarEstadoMedico();
            formularioAgregarEstadoMedico.ShowDialog();
        }

        private void modificarToolStripMenuItem16_Click(object sender, EventArgs e)
        {
            var formularioModificarEstadoMedico = new FormModificarEstadoMedico();
            formularioModificarEstadoMedico.ShowDialog();
        }

        private void eliminarToolStripMenuItem17_Click(object sender, EventArgs e)
        {
            var formularioEliminarEstadoMedico = new FormEliminarEstadoMedico();
            formularioEliminarEstadoMedico.ShowDialog();
        }

        private void parámetrosDeLaClínicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formularioParametrosClinica = new FormConfiguracionClinica();
            formularioParametrosClinica.ShowDialog();

            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();
            timerVencimiento.Interval = configuracion.IntervaloTimerMinutos * 60000;
        }
    }
}