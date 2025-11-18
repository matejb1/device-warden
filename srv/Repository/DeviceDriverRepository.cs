using device_warden_srv.Data;
using device_warden.Interface.Repository;

namespace device_warden_srv.Repository;

public class DeviceDriverRepository : IDeviceDriverRepository
{
    private readonly ApplicationDBContext _context;

    public DeviceDriverRepository(ApplicationDBContext dbContext)
    {
        _context = dbContext;
    }
}