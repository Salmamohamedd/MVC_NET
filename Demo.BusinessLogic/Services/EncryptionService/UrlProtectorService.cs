using Microsoft.AspNetCore.DataProtection;
namespace Demo.BusinessLogic.Services.EncryptionService
{
    public class UrlProtectorService : IUrlProtectorService
    {
        private readonly IDataProtector _protector;

        public UrlProtectorService(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("Controller.Ids");
        }

        public string Protect(string input) => _protector.Protect(input);
        public string Unprotect(string input) => _protector.Unprotect(input);
    }
}
