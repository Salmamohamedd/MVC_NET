using Demo.DataAccess.Models.Shared;
using System.Net;
using System.Net.Mail;

namespace Demo.BusinessLogic.Services.EmailSender
{
    public class EmailSender : IEmailSender
    {
        public void SendEmail(Email email)
        {
            // Protocol => SMTP
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            // username [email address of sender], password of sender
            client.Credentials = new NetworkCredential("salmaz4114@gmail.com", "reqqbbeiigjpqsnq");
            client.Send("salmaz@gmail.com", email.To, email.Subject, email.Body);
        }
    }
}
