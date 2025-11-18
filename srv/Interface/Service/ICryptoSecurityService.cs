namespace device_warden.Interface;

public interface ICryptoSecurityService
{
    public string EncryptString(string data);
    public string DecryptString(string data);
}