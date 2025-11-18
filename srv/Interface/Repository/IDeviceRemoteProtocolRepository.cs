using device_warden_srv.model;
using device_warden.DTO;

namespace device_warden.Interface.Repository;

public interface IDeviceRemoteProtocolRepository
{
    public Task<List<DeviceRemoteProtocol>> GetAllDeviceRemoteProtocols(int idDevice);
    public Task CreateDeviceRemoteProtocol(DeviceRemoteProtocol deviceRemoteProtocol);
    public Task UpdateDeviceRemoteProtocols(int id, DeviceRemoteProtocol deviceRemoteProtocol);
    public Task DeleteDeviceRemoteProtocol(int id);
}