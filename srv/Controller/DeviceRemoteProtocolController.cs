using device_warden_srv.model;
using device_warden.DTO;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/device-remote-protocol")]
public class DeviceRemoteProtocolController : ControllerBase
{
    private IDeviceRemoteProtocolService _deviceRemoteProtocolService;

    public DeviceRemoteProtocolController(IDeviceRemoteProtocolService deviceRemoteProtocolService)
    {
        _deviceRemoteProtocolService = deviceRemoteProtocolService;
    }

    [HttpGet("{idDevice}")]
    [Authorize]
    public async Task<IActionResult> GetAllDeviceRemoteProtocols([FromRoute] int idDevice)
    {
        List<DeviceRemoteProtocol> deviceRemoteProtocolList = await _deviceRemoteProtocolService.GetAllDeviceRemoteProtocols(idDevice);
        return Ok(deviceRemoteProtocolList);
    }

    [HttpPost("{idDevice}")]
    [Authorize]
    public async Task<IActionResult> AddDeviceRemoteProtocols([FromRoute] int idDevice, [FromBody] List<DeviceRemoteProtocolDTO> deviceRemoteProtocolList)
    {
        await _deviceRemoteProtocolService.CreateDeviceRemoteProtocols(idDevice, deviceRemoteProtocolList);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpPut("{idDevice}")]
    [Authorize]
    public async Task<IActionResult> EditDeviceRemoteProtocols([FromRoute] int idDevice, [FromBody] List<DeviceRemoteProtocol> deviceRemoteProtocolList)
    {
        await _deviceRemoteProtocolService.UpdateDeviceRemoteProtocols(idDevice, deviceRemoteProtocolList);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteDeviceRemoteProtocol([FromRoute] int id)
    {
        await _deviceRemoteProtocolService.DeleteDeviceRemoteProtocol(id);
        return Ok(EmptyResponse.voidOk());
    }

}