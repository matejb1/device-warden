using device_warden_srv.model;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/application-type")]
public class ApplicationTypeController : ControllerBase
{
    private readonly IApplicationTypeService _applicationTypeService;

    public ApplicationTypeController(IApplicationTypeService applicationTypeService)
    {
        _applicationTypeService = applicationTypeService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAllApplicationTypes()
    {
        List<ApplicationType> applicationTypes = await _applicationTypeService.GetApplicationTypes();
        return Ok(applicationTypes);
    }

}