using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit;
using System.Text;
using System.Threading.Tasks;
using Entidades.Core;

namespace Entidades.Servicios
{
    public class ServicioEmail
    {
        private string emailOrigen = "docturno562@gmail.com";
        private string contraseñaEmail = "sqrn twpc drdb jgke"; // Contraseña de la cuenta de correo electrónico

        public async Task EnviarClavePorEmail(string emailDestino, string contraseña, string nombreClinica)
        {
            string asunto = $"{nombreClinica} - Bienvenido a la clínica";

            string cuerpo = $@"
                <h2>¡Bienvenido a nuestro sistema de turnos!</h2>
                <p>Tu cuenta ha sido creada exitosamente.</p>
                <p>Tu contraseña temporal es: <strong>{contraseña}</strong></p>
                <p><em>Por tu seguridad, recomendamos cambiar esta contraseña apenas inicies sesión.</em></p>";

            await EnviarCorreoAsync(emailDestino, asunto, cuerpo);
        }

        public async Task EnviarEmailRecuperacion(string emailDestino, string contraseña, string nombreClinica)
        {

            string asunto = $"{nombreClinica} - Recuperación de Contraseña";

            string cuerpo = $@"
                <h3>Recuperación de cuenta</h3>
                <p>Hola, hemos recibido una solicitud para restablecer tu contraseña.</p>
                <p>Tu nueva contraseña temporal es: <strong>{contraseña}</strong></p>
                <p>Te recomendamos iniciar sesión y cambiar esta contraseña desde la configuración de tu perfil lo antes posible.</p>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(emailDestino, asunto, cuerpo);
        }

        public async Task NotificarTurnoCreadoAsync(Turno turno, int horasConfirmacion, bool cancelaAutomaticamente, string nombreClinica)
        {
            if (string.IsNullOrWhiteSpace(turno?.Paciente?.Persona?.Mail))
            {
                return;
            }

            string asunto = $"Turno Registrado - {nombreClinica}";

            DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);
            DateTime limiteConfirmacion = fechaHoraTurno.AddHours(-horasConfirmacion);

            string textoVencimiento;
            if (cancelaAutomaticamente)
            {
                textoVencimiento = limiteConfirmacion > DateTime.Now
                    ? $"Tiene tiempo para confirmarlo hasta {horasConfirmacion} horas antes (<strong>{limiteConfirmacion:dd/MM/yyyy HH:mm} hs</strong>); de lo contrario, será cancelado automáticamente."
                    : "Recuerde confirmarlo a la brevedad desde el sistema o comunicándose con recepción.";
            }
            else
            {
                textoVencimiento = limiteConfirmacion > DateTime.Now
                    ? $"Le solicitamos confirmar su asistencia al menos {horasConfirmacion} horas antes (<strong>{limiteConfirmacion:dd/MM/yyyy HH:mm} hs</strong>)."
                    : "Le solicitamos confirmar su asistencia antes del horario del turno desde el sistema o en recepción.";
            }

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <p>Hola {turno.Paciente.Persona.Nombre},</p>
                <p>Se ha registrado un nuevo turno para ti:</p>
                <ul>
                <li><strong>Fecha:</strong> {turno.Fecha:dd/MM/yyyy}</li>
                <li><strong>Hora:</strong> {turno.Hora:HH:mm}</li>
                <li><strong>Médico:</strong> {turno.Medico.Persona.NombreCompleto}</li>
                <li><strong>Especialidad:</strong> {turno.Especialidad.Nombre}</li>
                </ul>
                <p><strong>Estado:</strong> Pendiente de confirmación.</p>
                <p><strong>Recuerde:</strong> {textoVencimiento}</p>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(turno.Paciente.Persona.Mail, asunto, cuerpo);
        }

        public async Task NotificarRecordatorioTurnoAsync(Turno turno, int horasConfirmacion, string nombreClinica)
        {
            if (string.IsNullOrWhiteSpace(turno?.Paciente?.Persona?.Mail))
            {
                return;
            }

            string asunto = $"Recordatorio de Turno Pendiente - {nombreClinica}";

            DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);
            DateTime limiteConfirmacion = fechaHoraTurno.AddHours(-horasConfirmacion);

            string cuerpo = $@"
                <h3>Recordatorio de Turno</h3>
                <p>Hola {turno.Paciente.Persona.Nombre},</p>
                <p>Le recordamos que tiene un turno próximo pendiente de confirmación:</p>
                <ul>
                    <li><strong>Fecha:</strong> {turno.Fecha:dd/MM/yyyy}</li>
                    <li><strong>Hora: </strong> {turno.Hora:HH:mm}</li>
                    <li><strong>Médico:</strong> {turno.Medico.Persona.NombreCompleto}</li>
                    <li><strong>Especialidad:</strong> {turno.Especialidad.Nombre}</li>
                </ul>
                <p>Por favor, recuerde confirmar su asistencia antes del <strong>{limiteConfirmacion:dd/MM/yyyy HH:mm} hs</strong>.</p>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(turno.Paciente.Persona.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoModificadoAsync(Turno turno, string nombreClinica)
        {
            if (string.IsNullOrWhiteSpace(turno?.Paciente?.Persona?.Mail))
            {
                return;
            }

            string asunto = $"Turno Reprogramado - {nombreClinica}";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <p>Hola {turno.Paciente.Persona.Nombre},</p>
                <p>Se ha reprogramado su turno:</p>
                <ul>
                    <li><strong>Fecha:</strong> {turno.Fecha:dd/MM/yyyy}</li>
                    <li><strong>Hora: </strong> {turno.Hora:HH:mm}</li>
                    <li><strong>Médico:</strong> {turno.Medico.Persona.NombreCompleto}</li>
                    <li><strong>Especialidad:</strong> {turno.Especialidad.Nombre}</li>
                </ul>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(turno.Paciente.Persona.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoCanceladoAsync(Turno turno, string nombreClinica)
        {
            if (string.IsNullOrWhiteSpace(turno?.Paciente?.Persona?.Mail))
            {
                return;
            }

            string asunto = $"Turno Cancelado - {nombreClinica}";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <h3>Hola {turno.Paciente.Persona.Nombre},</h3>
                <p>Le informamos que su turno del <b>{turno.Fecha:dd/MM/yyyy}</b> a las <b>{turno.Hora:HH:mm} hs</b> con el Dr/a. {turno.Medico.Persona.NombreCompleto} en la especialidad {turno.Especialidad.Nombre} ha sido cancelado.</p>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(turno.Paciente.Persona.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoConfirmadoAsync(Turno turno, string nombreClinica)
        {
            if (string.IsNullOrWhiteSpace(turno?.Paciente?.Persona?.Mail))
            {
                return;
            }

            string asunto = $"Turno Confirmado - {nombreClinica}";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <h3>Hola {turno.Paciente.Persona.Nombre},</h3>
                <p>Le informamos que su turno del <b>{turno.Fecha:dd/MM/yyyy}</b> a las <b>{turno.Hora:HH:mm} hs</b> con el Dr/a. {turno.Medico.Persona.NombreCompleto} en la especialidad {turno.Especialidad.Nombre} ha sido confirmado exitosamente.</p>
                <br>
                <p>Saludos,<br>El equipo de {nombreClinica}.</p>";

            await EnviarCorreoAsync(turno.Paciente.Persona.Mail, asunto, cuerpo);
        }

        private async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpo)
        {
            if (string.IsNullOrWhiteSpace(destinatario))
            {
                return;
            }

            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(emailOrigen));
                email.To.Add(MailboxAddress.Parse(destinatario));
                email.Subject = asunto;

                email.Body = new TextPart(TextFormat.Html)
                {
                    Text = cuerpo
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(emailOrigen, contraseñaEmail);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al enviar el correo a {destinatario}: {ex.Message}");
            }
        }
    }
}
