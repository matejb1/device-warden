namespace device_warden.Interface;

public interface IShortcutService
{
    public byte[] GenerateShortcut(int idRemoteProtocol);
}