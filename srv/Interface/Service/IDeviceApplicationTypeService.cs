using device_warden_srv.model;

namespace device_warden.Interface;

public interface IDeviceApplicationTypeService
{
    public Task<List<DeviceApplicationType>> GetAllApplicationsByDeviceId(int idDevice);
    public Task AddApplications(List<DeviceApplicationType> applications, int idDevice);
    public Task UpdateApplication(int idDevice, List<DeviceApplicationType> applicationList);
    public Task DeleteApplication(int id);
}