using device_warden_srv.model;
using device_warden.DTO;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/device-applications")]
public class DeviceApplicationsController : ControllerBase
{

    private IDeviceApplicationTypeService _deviceApplicationTypeService;

    public DeviceApplicationsController(IDeviceApplicationTypeService deviceApplicationTypeService)
    {
        _deviceApplicationTypeService = deviceApplicationTypeService;
    }

    [HttpGet]
    [Route("{idDevice}")]
    [Authorize]
    public async Task<List<DeviceApplicationType>> GetAllApplicationsByDeviceId([FromRoute] int idDevice)
    {
        return await _deviceApplicationTypeService.GetAllApplicationsByDeviceId(idDevice);
    }

    [HttpPost]
    [Route("{idDevice}")]
    [Authorize]
    public async Task<IActionResult> AddApplication([FromRoute] int idDevice, [FromBody] List<DeviceApplicationType> applications)
    {
        await _deviceApplicationTypeService.AddApplications(applications, idDevice);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpPut]
    [Route("{idDevice}")]
    [Authorize]
    public async Task<IActionResult> UpdateApplication([FromRoute] int idDevice, [FromBody] List<DeviceApplicationType> applicationList)
    {
        await _deviceApplicationTypeService.UpdateApplication(idDevice, applicationList);
        return Ok(EmptyResponse.voidOk());
    }

    [HttpDelete]
    [Route("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteApplication([FromRoute] int id)
    {
        await _deviceApplicationTypeService.DeleteApplication(id);
        return Ok(EmptyResponse.voidOk());
    }
}