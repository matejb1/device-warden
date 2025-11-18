using device_warden_srv.Data;
using device_warden.Interface.Repository;

namespace device_warden_srv.Repository;

public class DriverRepository : IDriverRepository
{
    private readonly ApplicationDBContext _context;

    public DriverRepository(ApplicationDBContext dbContext)
    {
        _context = dbContext;
    }
}