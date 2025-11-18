using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class OsRepository : IOsRepository
{
    private readonly ApplicationDBContext _context;

    public OsRepository(ApplicationDBContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<List<Os>> GetOss()
    {
        return await _context.OSs.ToListAsync();
    }
}