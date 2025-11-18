using device_warden_srv.model;
using device_warden.DTO;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class DeviceRemoteProtocolService : IDeviceRemoteProtocolService
{
    private IDeviceRemoteProtocolRepository _deviceRemoteProtocolRepository;
    private readonly ICryptoSecurityService _cryptoSecurityService;
    public DeviceRemoteProtocolService(IDeviceRemoteProtocolRepository deviceRemoteProtocolRepository, ICryptoSecurityService cryptoSecurityService)
    {
        _deviceRemoteProtocolRepository = deviceRemoteProtocolRepository;
        _cryptoSecurityService = cryptoSecurityService;
    }

    public async Task<List<DeviceRemoteProtocol>> GetAllDeviceRemoteProtocols(int idDevice)
    {
        List<DeviceRemoteProtocol> items = await _deviceRemoteProtocolRepository.GetAllDeviceRemoteProtocols(idDevice);
        foreach (DeviceRemoteProtocol item in items)
        {
            item.Username = _cryptoSecurityService.DecryptString(item.Username);
            item.Password = _cryptoSecurityService.DecryptString(item.Password);
        }
        return items;
    }

    public async Task CreateDeviceRemoteProtocols(int idDevice, List<DeviceRemoteProtocolDTO> deviceRemoteProtocolList)
    {
        foreach (DeviceRemoteProtocolDTO deviceRemoteProtocol in deviceRemoteProtocolList)
        {
            await _deviceRemoteProtocolRepository.CreateDeviceRemoteProtocol(MapDeviceRemoteProtocolListDTOToEntity(idDevice, deviceRemoteProtocol));
        }
    }

    public async Task UpdateDeviceRemoteProtocols(int idDevice, List<DeviceRemoteProtocol> deviceRemoteProtocolList)
    {
        foreach (DeviceRemoteProtocol item in deviceRemoteProtocolList)
        {
            item.IdDevice = idDevice;
            item.Username = _cryptoSecurityService.EncryptString(item.Username);
            item.Password = _cryptoSecurityService.EncryptString(item.Password);

            if (item.Id == null)
            {
                await _deviceRemoteProtocolRepository.CreateDeviceRemoteProtocol(item);
            }
            else
            {
                await _deviceRemoteProtocolRepository.UpdateDeviceRemoteProtocols(item.Id.GetValueOrDefault(), item);
            }
        }
    }

    public async Task DeleteDeviceRemoteProtocol(int id)
    {
        await _deviceRemoteProtocolRepository.DeleteDeviceRemoteProtocol(id);
    }

    private DeviceRemoteProtocol MapDeviceRemoteProtocolListDTOToEntity(int idDevice, DeviceRemoteProtocolDTO deviceRemoteProtocolDTO)
    {
        DeviceRemoteProtocol _deviceRemoteProtocol = new DeviceRemoteProtocol();
        _deviceRemoteProtocol.IdDevice = idDevice;
        _deviceRemoteProtocol.IdRemoteProtocol = deviceRemoteProtocolDTO.IdRemoteProtocol;
        _deviceRemoteProtocol.Username = _cryptoSecurityService.EncryptString(deviceRemoteProtocolDTO.Username);
        _deviceRemoteProtocol.Password = _cryptoSecurityService.EncryptString(deviceRemoteProtocolDTO.Password);
        return _deviceRemoteProtocol;
    }
}