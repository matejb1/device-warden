using device_warden_srv.model;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/os")]
public class OsController : ControllerBase
{
    private readonly IOsService _osService;

    public OsController(IOsService osService)
    {
        _osService = osService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetOss()
    {
        List<Os> oss = await _osService.GetOss();
        return Ok(oss);
    }

}