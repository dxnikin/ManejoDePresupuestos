using System.Net;
using System.Net.Mail;

namespace ManejoPresupuesto.Servicios
{
    public interface IServicioEmail
    {
        Task EnviarEmailCambioPassword(string receptor, string enlace);
    }

    // cual es el principio de inversión de controles
    public class ServicioEmail(IConfiguration configuration) : IServicioEmail
    {
        public async Task EnviarEmailCambioPassword(string receptor, string enlace)
        {
            var email = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:EMAIL");
            var password = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:PASSWORD");
            var host = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:HOST");
            var puerto = configuration.GetValue<int>("CONFIGURACIONES_EMAIL:PUERTO");

            var cliente = new SmtpClient(host, puerto);
            cliente.EnableSsl = true;
            cliente.UseDefaultCredentials = false;

            cliente.Credentials = new NetworkCredential(email, password);
            var emisor = email;
            var subject = "¿Ha olvidado su contraseña?";
            var contenidoHtml = $@"Saludos,
                Esta mensaje le llega por que usted ha solicitado un cambio de contraseña.
                Si esta solicitud no fue hecha por usted favor de ignorar el mensaje.
                Para cambiar su contraseña haga click en el siguiente enlace:
                {enlace}
                Atentamente,
                Equipo Manejo Presupuesto";

            var mensaje = new MailMessage(emisor, receptor, subject, contenidoHtml);
            await cliente.SendMailAsync(mensaje);
        }
    }
}
