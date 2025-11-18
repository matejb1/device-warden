using device_warden_srv.model;

namespace device_warden.Interface;

public interface IRemoteProtocolService
{
    public Task<List<RemoteProtocol>> GetRemoteProtocols();
}