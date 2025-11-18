using device_warden_srv.model;

namespace device_warden.Interface.Repository;

public interface IDeviceApplicationTypeRepository
{
    public Task<List<DeviceApplicationType>> GetAllApplicationsByDeviceId(int idDevice);
    public Task AddApplication(DeviceApplicationType application);
    public Task UpdateApplication(int id, DeviceApplicationType application);
    public Task DeleteApplication(int id);
}