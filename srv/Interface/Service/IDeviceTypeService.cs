using device_warden_srv.model;

namespace device_warden.Interface;

public interface IDeviceTypeService
{
    public Task<List<DeviceType>> GetAllDeviceTypes();
}