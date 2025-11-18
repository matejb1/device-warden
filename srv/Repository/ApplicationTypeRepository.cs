using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class ApplicationTypeRepository : IApplicationTypeRepository
{
    private readonly ApplicationDBContext _context;

    public ApplicationTypeRepository(ApplicationDBContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<List<ApplicationType>> GetAllApplicationTypes()
    {
        return await _context.ApplicationTypes.ToListAsync();
    }
}