using device_warden_srv.model;
using device_warden.DTO;

namespace device_warden.Interface;

public interface IDeviceService
{
    public Task<List<Device>> GetAllDevices();
    public Task<DeviceDTO> GetDevice(long id);
    public Task CreateDevice(DeviceDTO device);
    public Task EditDevice(long id, DeviceDTO device);
    public Task DeleteDevice(long id);
}