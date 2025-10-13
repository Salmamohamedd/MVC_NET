namespace Demo.BusinessLogic.Services.EncryptionService
{
    public interface IUrlProtectorService
    {
        string Protect(string input);
        string Unprotect(string input);
    }
}
