using Demo.DataAccess.Models.Shared;

namespace Demo.BusinessLogic.Services.EmailSender
{
    public interface IEmailSender
    {
        void SendEmail(Email email); // Signature of method to send email
    }
}
