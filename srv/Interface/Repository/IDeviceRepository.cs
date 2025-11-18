using device_warden_srv.Data;
using device_warden_srv.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.Repository;

public interface IDeviceRepository
{
    public Task<List<Device>> GetAllDevices();
    public Task<Device> GetDevice(long id);
    public Task CreateDevice(Device device);
    public Task EditDevice(long id, Device device);
    public Task DeleteDevice(long id);
}