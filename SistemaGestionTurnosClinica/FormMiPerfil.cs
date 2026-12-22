using Controladora;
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
using System.Text.RegularExpressions;

namespace SistemaGestionTurnosClinica
{
    public partial class FormMiPerfil : Form
    {
        public Usuario usuario;

        public FormMiPerfil()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormMiPerfil_Load(object sender, EventArgs e)
        {
            usuario = Sesion.Instancia.UsuarioLogueado;
            var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuario.UsuarioId);

            txtUsuario.Text = usuario.NombreUsuario;
            txtDni.Text = persona != null && persona.Dni != 0 ? persona.Dni.ToString() : "";
            txtNombre.Text = persona?.Nombre ?? "";
            txtApellido.Text = persona?.Apellido ?? "";
            txtEmail.Text = persona?.Mail ?? "";
            txtTelefono.Text = persona?.Telefono?.ToString() ?? "";

            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoUsuarioId";
            cmbEstado.DataSource = ControladoraEstadosUsuario.Instancia.ListarEstados();
            cmbEstado.SelectedValue = usuario.EstadoUsuarioId;

            CargarGrupos();
            CargarAcciones();
        }

        private void CargarGrupos()
        {
            clbGrupos.Items.Clear();

            var grupos = ControladoraGrupos.Instancia.ListarGrupos();

            foreach (var grupo in grupos)
            {
                bool pertenece = usuario.Grupos != null && usuario.Grupos.Any(g => g.GrupoId == grupo.GrupoId);
                clbGrupos.Items.Add(grupo.Nombre, pertenece);
            }
        }

        private void CargarAcciones()
        {
            treeViewAcciones.Nodes.Clear();

            List<Accion> accionesEfectivas = new List<Accion>();
            RecolectarAccionesRecursivo(usuario.Permisos, accionesEfectivas);

            var accionesPorModulo = accionesEfectivas
                .Where(a => a.Formulario != null && a.Formulario.Modulo != null)
                .GroupBy(a => a.Formulario.Modulo.Nombre)
                .OrderBy(m => m.Key);

            foreach (var grupoModulo in accionesPorModulo)
            {
                TreeNode nodoModulo = new TreeNode(grupoModulo.Key);

                var accionesPorFormulario = grupoModulo
                    .GroupBy(a => a.Formulario.Nombre)
                    .OrderBy(f => f.Key);

                foreach (var grupoForm in accionesPorFormulario)
                {
                    TreeNode nodoFormulario = new TreeNode(grupoForm.Key);

                    foreach (var accion in grupoForm.OrderBy(a => a.Nombre))
                    {
                        nodoFormulario.Nodes.Add(new TreeNode(accion.Nombre));
                    }

                    nodoModulo.Nodes.Add(nodoFormulario);
                }

                treeViewAcciones.Nodes.Add(nodoModulo);
            }

            // Por si llegara a haber alguna acción sin Módulo cargado
            var accionesSinModulo = accionesEfectivas
                .Where(a => a.Formulario == null || a.Formulario.Modulo == null)
                .OrderBy(a => a.Nombre)
                .ToList();

            if (accionesSinModulo.Any())
            {
                TreeNode nodoOtros = new TreeNode("Otros Permisos");
                foreach (var accion in accionesSinModulo)
                {
                    nodoOtros.Nodes.Add(new TreeNode(accion.Nombre));
                }
                treeViewAcciones.Nodes.Add(nodoOtros);
            }

            treeViewAcciones.ExpandAll();
        }

        private void RecolectarAccionesRecursivo(IEnumerable<Componente> componentes, List<Accion> destino)
        {
            if (componentes == null)
            {
                return;
            }

            foreach (var comp in componentes)
            {
                if (comp is Accion accion)
                {
                    if (!destino.Any(a => a.AccionId == accion.AccionId))
                    {
                        destino.Add(accion);
                    }
                }
                else if (comp is Grupo grupo)
                {
                    RecolectarAccionesRecursivo(grupo.Hijos, destino);
                }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string dniTexto = txtDni.Text.Trim();
                string nombreUsuario = txtNombre.Text.Trim();
                string apellidoUsuario = txtApellido.Text.Trim();
                string emailUsuario = txtEmail.Text.Trim();
                string telefonoTexto = txtTelefono.Text.Trim();

                if (string.IsNullOrWhiteSpace(dniTexto) || !Regex.IsMatch(dniTexto, @"^\d{7,8}$"))
                {
                    MessageBox.Show("Ingrese un DNI válido (7 u 8 dígitos numéricos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDni.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(nombreUsuario) || !Regex.IsMatch(nombreUsuario, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                {
                    MessageBox.Show("El nombre es obligatorio y no puede contener números ni símbolos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(apellidoUsuario) || !Regex.IsMatch(apellidoUsuario, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                {
                    MessageBox.Show("El apellido es obligatorio y no puede contener números ni símbolos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApellido.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(telefonoTexto) || !Regex.IsMatch(telefonoTexto, @"^\d{8,13}$"))
                {
                    MessageBox.Show("Ingrese un número de teléfono válido (solo números, entre 8 y 13 dígitos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(emailUsuario) || !Regex.IsMatch(emailUsuario, @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                {
                    MessageBox.Show("Ingrese un correo electrónico válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                int dni = int.Parse(dniTexto);
                long telefono = long.Parse(telefonoTexto);

                ControladoraUsuarios.Instancia.ModificarUsuario(usuario.UsuarioId, usuario.NombreUsuario, dni, nombreUsuario, apellidoUsuario, emailUsuario, telefono, usuario.EstadoUsuarioId);
                
                MessageBox.Show("Tus datos personales fueron actualizados con éxito", "Perfil Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
