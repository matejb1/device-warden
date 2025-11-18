using device_warden_srv.model;

namespace device_warden.Interface;

public interface IOsService
{
    public Task<List<Os>> GetOss();
}