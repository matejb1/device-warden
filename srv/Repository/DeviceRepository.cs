using device_warden_srv.Data;
using device_warden_srv.model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class DeviceRepository : IDeviceRepository
{
    private readonly ApplicationDBContext _context;

    public DeviceRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<Device>> GetAllDevices()
    {
        return await _context.Devices.ToListAsync();
    }

    public async Task<Device> GetDevice(long id)
    {
        return await _context.Devices.FindAsync(id);
    }

    public async Task CreateDevice(Device device)
    {
        await _context.Devices.AddAsync(device);
        await _context.SaveChangesAsync();
    }

    public async Task EditDevice(long id, Device device)
    {
        Device dev = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id);
        if (dev == null)
        {
            return;
        }

        dev.IdDeviceType = device.IdDeviceType;
        dev.Specification = device.Specification;
        dev.Hostname = device.Hostname;
        dev.IP = device.IP;
        dev.Description = device.Description;
        dev.IsSerial = device.IsSerial;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteDevice(long id)
    {
        Device dev = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id);

        if (dev == null)
        {
            return;
        }
        _context.Devices.Remove(dev);
        await _context.SaveChangesAsync();
    }
}