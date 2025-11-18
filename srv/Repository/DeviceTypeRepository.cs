using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class DeviceTypeRepository : IDeviceTypeRepository
{
    private readonly ApplicationDBContext _context;

    public DeviceTypeRepository(ApplicationDBContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<List<DeviceType>> GetAllDeviceTypes()
    {
        return await _context.DevicesTypes.ToListAsync();
    }
}