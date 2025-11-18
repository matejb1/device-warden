using device_warden_srv.model;
using device_warden_srv.Repository;
using device_warden.DTO;
using device_warden.Interface;

namespace device_warden_srv.Service;

public class DeviceService : IDeviceService
{
    private IDeviceRepository _deviceRepository;

    public DeviceService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public Task<List<Device>> GetAllDevices()
    {
        return _deviceRepository.GetAllDevices();
    }

    public async Task<DeviceDTO> GetDevice(long id)
    {
        Device device = await _deviceRepository.GetDevice(id);
        return this.MapToDeviceDTO(device);
    }

    public async Task CreateDevice(DeviceDTO device)
    {
        await _deviceRepository.CreateDevice(this.MapToDevice(device));
    }

    public async Task EditDevice(long id, DeviceDTO device)
    {
        await _deviceRepository.EditDevice(id, MapToDevice(device));
    }

    public async Task DeleteDevice(long id)
    {
        await _deviceRepository.DeleteDevice(id);
    }

    private Device MapToDevice(DeviceDTO deviceDto)
    {
        Device device = new Device();
        device.Id = deviceDto.Id;
        device.Hostname = deviceDto.Hostname;
        device.Description = deviceDto.Description;
        device.IsSerial = deviceDto.is_serial;
        device.IP = deviceDto.IP;
        device.Specification = deviceDto.Specification;
        device.IdOs = deviceDto.IdOs;
        device.IdDeviceType = deviceDto.IdDeviceType;
        return device;
    }

    private DeviceDTO MapToDeviceDTO(Device device)
    {
        DeviceDTO deviceDto = new DeviceDTO();
        deviceDto.Id = device.Id;
        deviceDto.Hostname = device.Hostname;
        deviceDto.Description = device.Description;
        deviceDto.is_serial = device.IsSerial;
        deviceDto.IP = device.IP;
        deviceDto.Specification = device.Specification;
        deviceDto.IdOs = device.IdOs;
        deviceDto.IdDeviceType = device.IdDeviceType;
        return deviceDto;
    }
}