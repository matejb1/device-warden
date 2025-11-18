using device_warden_srv.model;
using device_warden.DTO;

namespace device_warden.Interface;

public interface IDeviceRemoteProtocolService
{
    public Task<List<DeviceRemoteProtocol>> GetAllDeviceRemoteProtocols(int idDevice);
    public Task CreateDeviceRemoteProtocols(int idDevice, List<DeviceRemoteProtocolDTO> deviceRemoteProtocolList);
    public Task UpdateDeviceRemoteProtocols(int idDevice, List<DeviceRemoteProtocol> deviceRemoteProtocol);
    public Task DeleteDeviceRemoteProtocol(int id);
}