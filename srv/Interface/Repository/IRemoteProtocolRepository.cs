using device_warden_srv.model;

namespace device_warden.Interface.Repository;

public interface IRemoteProtocolRepository
{
    public Task<List<RemoteProtocol>> GetAllRemoteProcols();
}