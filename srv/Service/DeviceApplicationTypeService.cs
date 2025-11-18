using device_warden_srv.model;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class DeviceApplicationTypeService : IDeviceApplicationTypeService
{

    private IDeviceApplicationTypeRepository _deviceApplicationTypeRepository;
    private readonly ICryptoSecurityService _cryptoSecurityService;

    public DeviceApplicationTypeService(IDeviceApplicationTypeRepository deviceApplicationTypeRepository, ICryptoSecurityService cryptoSecurityService)
    {
        _deviceApplicationTypeRepository = deviceApplicationTypeRepository;
        _cryptoSecurityService = cryptoSecurityService;
    }

    public async Task<List<DeviceApplicationType>> GetAllApplicationsByDeviceId(int idDevice)
    {
        List<DeviceApplicationType> allApplicationsByDeviceId = await _deviceApplicationTypeRepository.GetAllApplicationsByDeviceId(idDevice);

        foreach (DeviceApplicationType application in allApplicationsByDeviceId)
        {
            application.Username = _cryptoSecurityService.DecryptString(application.Username);
            application.Password = _cryptoSecurityService.DecryptString(application.Password);
        }
        return allApplicationsByDeviceId;
    }

    public async Task AddApplications(List<DeviceApplicationType> applications, int idDevice)
    {
        foreach (var application in applications)
        {
            application.IdDevice = idDevice;
            application.Username = _cryptoSecurityService.EncryptString(application.Username);
            application.Password = _cryptoSecurityService.EncryptString(application.Password);
            await _deviceApplicationTypeRepository.AddApplication(application);
        }
    }

    public async Task UpdateApplication(int idDevice, List<DeviceApplicationType> applicationList)
    {
        foreach (DeviceApplicationType item in applicationList)
        {
            item.IdDevice = idDevice;
            item.Username = _cryptoSecurityService.EncryptString(item.Username);
            item.Password = _cryptoSecurityService.EncryptString(item.Password);
            if (item.Id == null)
            {
                await _deviceApplicationTypeRepository.AddApplication(item);
            }
            else
            {
                await _deviceApplicationTypeRepository.UpdateApplication(idDevice, item);
            }
        }
    }

    public async Task DeleteApplication(int id)
    {
        await _deviceApplicationTypeRepository.DeleteApplication(id);
    }
}