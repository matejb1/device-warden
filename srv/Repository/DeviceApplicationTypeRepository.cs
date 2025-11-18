using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class DeviceApplicationTypeRepository : IDeviceApplicationTypeRepository
{
    private readonly ApplicationDBContext _context;
    public DeviceApplicationTypeRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<DeviceApplicationType>> GetAllApplicationsByDeviceId(int idDevice)
    {
        return await _context //
            .DeviceApplicationTypes //
            .Where(x => x.IdDevice == idDevice) //
            .OrderBy(x => x.Id) //
            .ToListAsync();
    }

    public async Task AddApplication(DeviceApplicationType application)
    {
        await _context.DeviceApplicationTypes.AddAsync(application);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateApplication(int id, DeviceApplicationType application)
    {
        DeviceApplicationType _application = await _context.DeviceApplicationTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (_application == null)
        {
            return;
        }

        _application.Username = application.Username;
        _application.Password = application.Password;
        _application.Name = application.Name;
        _application.Url = application.Url;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteApplication(int id)
    {
        DeviceApplicationType _application = await _context.DeviceApplicationTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (_application == null)
        {
            return;
        }
        _context.DeviceApplicationTypes.Remove(_application);
        await _context.SaveChangesAsync();
    }
}