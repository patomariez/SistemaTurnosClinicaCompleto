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
        private string contraseñaEmail = "dczo fqzw uhht ufuo"; // Contraseña de la cuenta de correo electrónico
        private string numeroWhatsAppClinica = "3462381300"; // Número de WhatsApp personal

        public async Task EnviarClavePorEmail(string emailDestino, string contraseña)
        {
            string asunto = "DocTurno - Bienvenido a la clínica";

            string cuerpo = $@"
                <h2>¡Bienvenido a nuestro sistema de turnos!</h2>
                <p>Tu cuenta ha sido creada exitosamente.</p>
                <p>Tu contraseña temporal es: <strong>{contraseña}</strong></p>
                <p><em>Por tu seguridad, recomendamos cambiar esta contraseña apenas inicies sesión.</em></p>";

            await EnviarCorreoAsync(emailDestino, asunto, cuerpo);
        }

        public async Task EnviarEmailRecuperacion(string emailDestino, string contraseña)
        {

            string asunto = "DocTurno - Recuperación de Contraseña";

            string cuerpo = $@"
                <h3>Recuperación de cuenta</h3>
                <p>Hola, hemos recibido una solicitud para restablecer tu contraseña.</p>
                <p>Tu nueva contraseña temporal es: <strong>{contraseña}</strong></p>
                <p>Te recomendamos iniciar sesión y cambiar esta contraseña desde la configuración de tu perfil lo antes posible.</p>
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>";

            await EnviarCorreoAsync(emailDestino, asunto, cuerpo);
        }

        public async Task NotificarTurnoCreadoAsync(Turno turno)
        {
            string textoPredefinido = $"Hola, soy {turno.Paciente.Usuario.NombreCompleto} (DNI: {turno.Paciente.DNI}). Quiero confirmar mi turno del {turno.Fecha:dd/MM/yyyy} a las {turno.Hora:hh:mm} con el Dr/a. {turno.Medico.Usuario.Apellido}.";
            string urlWhatsApp = $"https://wa.me/{numeroWhatsAppClinica}?text={Uri.EscapeDataString(textoPredefinido)}";

            string asunto = "Turno Creado - DocTurno";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <p>Hola {turno.Paciente.Usuario.Nombre},</p>
                <p>Se ha creado un nuevo turno para ti:</p>
                <ul>
                    <li><strong>Fecha:</strong> {turno.Fecha.ToString("f")}</li>
                    <li><strong>Hora: </strong> {turno.Hora.ToString("t")}</li>
                    <li><strong>Médico:</strong> {turno.Medico.Usuario.NombreCompleto}</li>
                    <li><strong>Especialidad:</strong> {turno.Especialidad.Nombre}</li>
                </ul>
                <p>Para confirmar su asistencia, haga clic en el siguiente enlace para enviarnos un WhatsApp:</p>
                <br>
                <a href='{{urlWhatsApp}}' style='background-color:#25D366; color:white; padding:10px 20px; text-decoration:none; border-radius:5px; font-weight:bold;'>Confirmar por WhatsApp</a>"";
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>";

            await EnviarCorreoAsync(turno.Paciente.Usuario.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoModificadoAsync(Turno turno)
        {
            string textoPredefinido = $"Hola, soy {turno.Paciente.Usuario.NombreCompleto} (DNI: {turno.Paciente.DNI}). Quiero confirmar mi turno del {turno.Fecha:dd/MM/yyyy} a las {turno.Hora:hh:mm} con el Dr/a. {turno.Medico.Usuario.Apellido}.";
            string urlWhatsApp = $"https://wa.me/{numeroWhatsAppClinica}?text={Uri.EscapeDataString(textoPredefinido)}";

            string asunto = "Turno Reprogramado - DocTurno";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <p>Hola {turno.Paciente.Usuario.Nombre},</p>
                <p>Se ha reprogramado su turno:</p>
                <ul>
                    <li><strong>Fecha:</strong> {turno.Fecha.ToString("f")}</li>
                    <li><strong>Hora: </strong> {turno.Hora.ToString("t")}</li>
                    <li><strong>Médico:</strong> {turno.Medico.Usuario.NombreCompleto}</li>
                    <li><strong>Especialidad:</strong> {turno.Especialidad.Nombre}</li>
                </ul>
                <p>Para confirmar su asistencia, haga clic en el siguiente enlace para enviarnos un WhatsApp:</p>
                <br>
                <a href='{{urlWhatsApp}}' style='background-color:#25D366; color:white; padding:10px 20px; text-decoration:none; border-radius:5px; font-weight:bold;'>Confirmar por WhatsApp</a>"";
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>";

            await EnviarCorreoAsync(turno.Paciente.Usuario.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoCanceladoAsync(Turno turno)
        {
            string asunto = "Turno Cancelado - DocTurno";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <h3>Hola {turno.Paciente.Usuario.Nombre},</h3>
                <p>Le informamos que su turno del <b>{turno.Fecha:dd/MM/yyyy}</b> a las <b>{turno.Hora:hh\:mm} hs</b> con el Dr/a. {turno.Medico.Usuario.NombreCompleto} en la especialidad {turno.Especialidad.Nombre} ha sido cancelado.</p>"";
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>";

            await EnviarCorreoAsync(turno.Paciente.Usuario.Mail, asunto, cuerpo);
        }

        public async Task NotificarTurnoConfirmadoAsync(Turno turno)
        {
            string asunto = "Turno Confirmado - DocTurno";

            string cuerpo = $@"
                <h3>Notificación de Turno</h3>
                <h3>Hola {turno.Paciente.Usuario.Nombre},</h3>
                <p>Le informamos que su turno del <b>{turno.Fecha:dd/MM/yyyy}</b> a las <b>{turno.Hora:hh\:mm} hs</b> con el Dr/a. {turno.Medico.Usuario.NombreCompleto} en la especialidad {turno.Especialidad.Nombre} ha sido confirmado exitosamente.</p>""
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>";

            await EnviarCorreoAsync(turno.Paciente.Usuario.Mail, asunto, cuerpo);
        }

        private async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpo)
        {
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
