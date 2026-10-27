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

namespace Entidades.Servicios
{
    public class ServicioEmail
    {
        public async Task EnviarClavePorEmail(string emailDestino, string contraseña)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse("docturno562@gmail.com"));
                email.To.Add(MailboxAddress.Parse(emailDestino));
                email.Subject = "DocTurno - Bienvenido a la clínica";

                email.Body = new TextPart(TextFormat.Html)
                {
                    Text = $@"
                <h2>¡Bienvenido a nuestro sistema de turnos!</h2>
                <p>Tu cuenta ha sido creada exitosamente.</p>
                <p>Tu contraseña temporal es: <strong>{contraseña}</strong></p>
                <p><em>Por tu seguridad, recomendamos cambiar esta contraseña apenas inicies sesión.</em></p>"
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync("docturno562@gmail.com", "dczo fqzw uhht ufuo");
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

            }
            catch (Exception ex)
            {
                throw new Exception("Error al enviar el correo con la credencial: " + ex.Message);
            }
        }

        public async Task EnviarEmailRecuperacion(string emailDestino, string contraseña)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse("docturno562@gmail.com"));
                email.To.Add(MailboxAddress.Parse(emailDestino));
                email.Subject = "DocTurno - Recuperación de Contraseña";

                email.Body = new TextPart(TextFormat.Html)
                {
                    Text = $@"
                <h3>Recuperación de cuenta</h3>
                <p>Hola, hemos recibido una solicitud para restablecer tu contraseña.</p>
                <p>Tu nueva contraseña temporal es: <strong>{contraseña}</strong></p>
                <p>Te recomendamos iniciar sesión y cambiar esta contraseña desde la configuración de tu perfil lo antes posible.</p>
                <br>
                <p>Saludos,<br>El equipo de DocTurno.</p>"
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync("docturno562@gmail.com", "dczo fqzw uhht ufuo");
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

            }
            catch (Exception ex)
            {
                throw new Exception("Error al enviar el correo con la credencial: " + ex.Message);
            }
        }

        public async Task<List<(int IdTurno, string Accion)>> LeerRespuestasDePacientesAsync()
        {
            var respuestasProcesadas = new List<(int IdTurno, string Accion)>();

            try
            {
                using var client = new ImapClient();
                await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync("docturno562@gmail.com", "dczo fqzw uhht ufuo");

                await client.Inbox.OpenAsync(FolderAccess.ReadWrite);

                var correosNoLeidos = await client.Inbox.SearchAsync(SearchQuery.NotSeen);

                foreach (var uid in correosNoLeidos)
                {
                    var mensaje = await client.Inbox.GetMessageAsync(uid);
                    string asunto = mensaje.Subject.ToUpper();

                    if (asunto.Contains("RESPUESTA_TURNO_"))
                    {
                        string[] partes = asunto.Split('_');

                        if (partes.Length >= 4 && int.TryParse(partes[2], out int idTurno))
                        {
                            string accion = partes[3];

                            respuestasProcesadas.Add((idTurno, accion));

                            await client.Inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
                        }
                    }
                }

                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer correos IMAP: " + ex.Message);
            }

            return respuestasProcesadas;
        }
    }
}
