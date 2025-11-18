using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden.DTO;
using device_warden.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public class DeviceRemoteProtocolRepository : IDeviceRemoteProtocolRepository
{

    private readonly ApplicationDBContext _context;

    public DeviceRemoteProtocolRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<DeviceRemoteProtocol>> GetAllDeviceRemoteProtocols(int idDevice)
    {
        return await _context.DeviceRemoteProtocols.Where(x => x.IdDevice == idDevice).OrderBy(x => x.Id).ToListAsync();
    }

    public async Task CreateDeviceRemoteProtocol(DeviceRemoteProtocol deviceRemoteProtocol)
    {
        _context.DeviceRemoteProtocols.Add(deviceRemoteProtocol);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateDeviceRemoteProtocols(int id, DeviceRemoteProtocol deviceRemoteProtocol)
    {
        DeviceRemoteProtocol _deviceRemoteProtocol = await _context.DeviceRemoteProtocols.FirstOrDefaultAsync(x => x.Id == id);
        _deviceRemoteProtocol.IdRemoteProtocol = deviceRemoteProtocol.IdRemoteProtocol;
        _deviceRemoteProtocol.Username = deviceRemoteProtocol.Username;
        _deviceRemoteProtocol.Password = deviceRemoteProtocol.Password;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteDeviceRemoteProtocol(int id)
    {
        DeviceRemoteProtocol _deviceRemoteProtocol = await _context.DeviceRemoteProtocols.FirstOrDefaultAsync(x => x.Id == id);
        _context.DeviceRemoteProtocols.Remove(_deviceRemoteProtocol);
        await _context.SaveChangesAsync();
    }
}