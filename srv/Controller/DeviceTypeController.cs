using device_warden_srv.model;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/device-type")]
public class DeviceTypeController : ControllerBase
{
    private readonly IDeviceTypeService _deviceTypeService;

    public DeviceTypeController(IDeviceTypeService deviceTypeService)
    {
        _deviceTypeService = deviceTypeService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllDeviceTypes()
    {
        List<DeviceType> deviceTypes = await _deviceTypeService.GetAllDeviceTypes();
        return Ok(deviceTypes);
    }

}