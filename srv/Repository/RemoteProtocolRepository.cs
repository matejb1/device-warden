using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class RemoteProtocolRepository : IRemoteProtocolRepository
{
    private readonly ApplicationDBContext _context;

    public RemoteProtocolRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<RemoteProtocol>> GetAllRemoteProcols()
    {
        return await _context.RemoteProtocols.ToListAsync();
    }
}