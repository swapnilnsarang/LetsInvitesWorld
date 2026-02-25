using Microsoft.AspNetCore.DataProtection;

public class UrlEncryptor
{
    private readonly IDataProtector _protector;

    public UrlEncryptor(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("UrlEncryptorTemplates");
    }

    public string Encrypt(string plainText)
    {
        return _protector.Protect(plainText);
    }

    public string Decrypt(string cipherText)
    {
        return _protector.Unprotect(cipherText);
    }
}