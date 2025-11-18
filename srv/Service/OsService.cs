using device_warden_srv.model;
using device_warden_srv.Repository;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class OsService : IOsService
{

    private readonly IOsRepository _osRepository;

    public OsService(IOsRepository osRepository)
    {
        _osRepository = osRepository;
    }

    public async Task<List<Os>> GetOss()
    {
        return await _osRepository.GetOss();
    }
}