namespace device_warden.DTO;

public class DeviceRemoteProtocolDTO
{
    public string Username { get; set; }
    public string Password { get; set; }
    public required int IdRemoteProtocol { get; set; }
}