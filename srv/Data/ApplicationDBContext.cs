using device_warden_srv.model;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Data;

public class ApplicationDBContext : DbContext
{

    public ApplicationDBContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<Device> Devices { get; set; }
    public DbSet<DeviceType> DevicesTypes { get; set; }
    public DbSet<RemoteProtocol> RemoteProtocols { get; set; }
    public DbSet<Os> OSs { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<ApplicationType> ApplicationTypes { get; set; }
    public DbSet<DeviceApplicationType> DeviceApplicationTypes { get; set; }
    public DbSet<DeviceRemoteProtocol> DeviceRemoteProtocols { get; set; }
}