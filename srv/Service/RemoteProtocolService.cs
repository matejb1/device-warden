using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class RemoteProtocolService : IRemoteProtocolService
{
    private readonly IRemoteProtocolRepository _remoteProtocolRepository;

    public RemoteProtocolService(IRemoteProtocolRepository remoteProtocolRepository)
    {
        _remoteProtocolRepository = remoteProtocolRepository;
    }

    public async Task<List<RemoteProtocol>> GetRemoteProtocols()
    {
        return await _remoteProtocolRepository.GetAllRemoteProcols();
    }
}