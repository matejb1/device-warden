using device_warden_srv.model;

namespace device_warden.Interface.Repository;

public interface IDeviceTypeRepository
{
    public Task<List<DeviceType>> GetAllDeviceTypes();
}