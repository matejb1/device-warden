using device_warden_srv.model;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class DeviceTypeService : IDeviceTypeService
{

    private readonly IDeviceTypeRepository _deviceTypeRepository;

    public DeviceTypeService(IDeviceTypeRepository deviceTypeRepository)
    {
        _deviceTypeRepository = deviceTypeRepository;
    }


    public async Task<List<DeviceType>> GetAllDeviceTypes()
    {
        return await _deviceTypeRepository.GetAllDeviceTypes();
    }
}