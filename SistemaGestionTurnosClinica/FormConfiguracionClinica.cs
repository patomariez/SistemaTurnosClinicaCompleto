using Controladora;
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
    public partial class FormConfiguracionClinica : Form
    {
        public FormConfiguracionClinica()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConfiguracionClinica_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();

                txtNombreClinica.Text = configuracion.NombreClinica;
                txtDireccionClinica.Text = configuracion.DireccionClinica;
                txtTelefonoClinica.Text = configuracion.TelefonoClinica;

                chkCancelarNoConfirmados.Checked = configuracion.CancelarNoConfirmadosAutomaticamente;
                numHorasConfirmacion.Value = configuracion.HorasAnticipacionConfirmacion;
                numHorasRecordatorio.Value = configuracion.HorasAnticipacionRecordatorio;
                numDiasHorizonte.Value = configuracion.DiasHorizonteReserva;
                numToleranciaAusencia.Value = configuracion.MinutosToleranciaAusencia;
                numIntervaloTimer.Value = configuracion.IntervaloTimerMinutos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la configuración: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreClinica.Text) || txtNombreClinica.Text.Trim().Length < 3 || txtNombreClinica.Text.Trim().Length > 100)
                {
                    MessageBox.Show("Ingrese un nombre de clínica válido (entre 3 y 100 caracteres)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombreClinica.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDireccionClinica.Text) || txtDireccionClinica.Text.Trim().Length < 5 || txtDireccionClinica.Text.Trim().Length > 150)
                {
                    MessageBox.Show("Ingrese una dirección institucional válida (entre 5 y 150 caracteres)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDireccionClinica.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTelefonoClinica.Text) || !Regex.IsMatch(txtTelefonoClinica.Text.Trim(), @"^\d{8,13}$"))
                {
                    MessageBox.Show("Ingrese un número de teléfono válido (solo números, entre 8 y 13 dígitos, sin guiones ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefonoClinica.Focus();
                    return;
                }

                if (numHorasConfirmacion.Value < 1 || numHorasConfirmacion.Value > 168)
                {
                    MessageBox.Show("Las horas de anticipación para confirmar/cancelar deben estar entre 1 y 168 horas", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numHorasConfirmacion.Focus();
                    return;
                }

                if (numHorasRecordatorio.Value < 1 || numHorasRecordatorio.Value > 336)
                {
                    MessageBox.Show("Las horas de anticipación para recordatorio deben estar entre 1 y 336 horas", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numHorasRecordatorio.Focus();
                    return;
                }

                if (numDiasHorizonte.Value < 1 || numDiasHorizonte.Value > 365)
                {
                    MessageBox.Show("El horizonte máximo de reserva debe estar entre 1 y 365 días", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numDiasHorizonte.Focus();
                    return;
                }

                if (numToleranciaAusencia.Value < 0 || numToleranciaAusencia.Value > 240)
                {
                    MessageBox.Show("Los minutos de tolerancia de ausencia deben estar entre 0 y 240 minutos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numToleranciaAusencia.Focus();
                    return;
                }

                if (numIntervaloTimer.Value < 1 || numIntervaloTimer.Value > 60)
                {
                    MessageBox.Show("El intervalo del proceso automático debe estar entre 1 y 60 minutos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numIntervaloTimer.Focus();
                    return;
                }

                string nombreCli = txtNombreClinica.Text.Trim();
                string direccionCli = txtDireccionClinica.Text.Trim();
                string telefonoCli = txtTelefonoClinica.Text.Trim();
                int horasAntConfirmacion = Convert.ToInt32(numHorasConfirmacion.Value);
                int horasAntRecordatorio = Convert.ToInt32(numHorasRecordatorio.Value);
                bool cancelarNoConfirmados = chkCancelarNoConfirmados.Checked;
                int diasHorizonte = Convert.ToInt32(numDiasHorizonte.Value);
                int toleranciaAusencia = Convert.ToInt32(numToleranciaAusencia.Value);
                int intervaloTimer = Convert.ToInt32(numIntervaloTimer.Value);

                ControladoraConfiguracionClinica.Instancia.ModificarConfiguracion(nombreCli, direccionCli, telefonoCli, horasAntConfirmacion, horasAntRecordatorio, cancelarNoConfirmados, diasHorizonte, toleranciaAusencia, intervaloTimer);

                MessageBox.Show("Parámetros de la clínica actualizados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
