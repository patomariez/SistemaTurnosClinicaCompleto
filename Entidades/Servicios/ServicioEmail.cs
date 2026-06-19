using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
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
                email.Subject = "Bienvenido a la Clínica - Tu contraseña temporal";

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
    }
}
