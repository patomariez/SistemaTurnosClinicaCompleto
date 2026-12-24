using Entidades.Parámetros;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraConfiguracionClinica
    {
        private static ControladoraConfiguracionClinica instancia;

        public static ControladoraConfiguracionClinica Instancia
        {
            get
            {
                if (instancia == null)
                {   
                    return instancia = new ControladoraConfiguracionClinica();
                }

                return instancia;
            }
        }

        public ConfiguracionClinica ObtenerConfiguracion()
        {
            using (var context = new Context())
            {
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);
                return repositorioConfiguracion.ObtenerConfiguracion() ?? new ConfiguracionClinica { ConfiguracionClinicaId = 1 };
            }
        }

        public void ModificarConfiguracion(string nombreCli, string direccionCli, string telefonoCli, int horasAntConfirmacion, int horasAntRecordatorio, bool cancelarNoConfirmadosAuto, int diasHorizonteReserva, int minToleranciaAusencia, int intervaloTimMinutos)
        {
            using (var context = new Context())
            {
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);
                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();

                if (configuracion == null)
                {
                    throw new Exception("No se encontró el registro de configuración institucional en la base de datos");
                }

                if (horasAntRecordatorio < horasAntConfirmacion)
                {
                    throw new Exception("Las horas de anticipación para el recordatorio deben ser mayores o iguales a las horas límite de confirmación/cancelación");
                }

                if (diasHorizonteReserva * 24 <= horasAntRecordatorio)
                {
                    throw new Exception("El horizonte máximo de reserva (en horas) debe superar el plazo de anticipación del recordatorio");
                }

                configuracion.NombreClinica = nombreCli;
                configuracion.DireccionClinica = direccionCli;
                configuracion.TelefonoClinica = telefonoCli;
                configuracion.HorasAnticipacionConfirmacion = horasAntConfirmacion;
                configuracion.HorasAnticipacionRecordatorio = horasAntRecordatorio;
                configuracion.CancelarNoConfirmadosAutomaticamente = cancelarNoConfirmadosAuto;
                configuracion.DiasHorizonteReserva = diasHorizonteReserva;
                configuracion.MinutosToleranciaAusencia = minToleranciaAusencia;
                configuracion.IntervaloTimerMinutos = intervaloTimMinutos;

                repositorioConfiguracion.Modificar(configuracion);
            }
        }
    }
}
