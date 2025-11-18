using System.Collections;
using device_warden_srv.Data;
using device_warden_srv.model;
using device_warden_srv.Repository;
using device_warden.DTO;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.controller;

[ApiController]
[Route("/devices")]
public class DeviceController : ControllerBase
{
    private IDeviceService _deviceService;

    public DeviceController(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllDevices()
    {
        List<Device> devices = await _deviceService.GetAllDevices();
        return Ok(devices);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetDevice([FromRoute] long id)
    {
        DeviceDTO device = await _deviceService.GetDevice(id);
        return Ok(device);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddDevice([FromBody] DeviceDTO device)
    {
        await _deviceService.CreateDevice(device);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateDevice([FromRoute] long id, [FromBody] DeviceDTO device)
    {
        await _deviceService.EditDevice(id, device);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteDevice([FromRoute] long id)
    {
        await _deviceService.DeleteDevice(id);
        return Ok(EmptyResponse.voidOk());
    }

}