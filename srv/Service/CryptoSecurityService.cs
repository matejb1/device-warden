using System.Security.Cryptography;
using System.Text;
using device_warden.Interface;

namespace device_warden_srv.Service;

public class CryptoSecurityService : ICryptoSecurityService
{
    private RSA _rsaPublic;
    private RSA _rsaPrivate;

    private readonly IConfiguration _conf;

    public CryptoSecurityService(IConfiguration conf)
    {
        _conf = conf;
        LoadCerts();
    }

    private void LoadCerts()
    {
        _rsaPublic = RSA.Create();
        _rsaPrivate = RSA.Create();
        try
        {
            _rsaPublic.ImportFromPem(File.ReadAllText(_conf["CERTIFICATES:PUBLIC_KEY"]));
            _rsaPrivate.ImportFromPem(File.ReadAllText(_conf["CERTIFICATES:PRIVATE_KEY"]));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Failed to load certificate public/private key. Error: " + ex.Message);
        }
    }

    public string EncryptString(string data)
    {
        return Convert.ToBase64String(_rsaPublic.Encrypt(Encoding.UTF8.GetBytes(data), RSAEncryptionPadding.Pkcs1));
    }

    public string DecryptString(string data)
    {
        return Encoding.UTF8.GetString(_rsaPrivate.Decrypt(Convert.FromBase64String(data), RSAEncryptionPadding.Pkcs1));
    }

}