using device_warden_srv.model;

namespace device_warden.Interface.Repository;

public interface IOsRepository
{
    public Task<List<Os>> GetOss();
}