namespace device_warden.DTO;

public class DeviceDTO
{
    public long Id { get; set; }

    public string Hostname { get; set; }

    public string IP { get; set; }

    public bool is_serial { get; set; }

    public string? Description { get; set; }

    public string? Specification { get; set; }

    public int IdDeviceType { get; set; }

    public int IdOs { get; set; }

}