using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/shortcuts")]
public class ShortcutController : ControllerBase
{
    private readonly IShortcutService _shortcutService;

    public ShortcutController(IShortcutService shortcutService)
    {
        _shortcutService = shortcutService;
    }

    [HttpGet("{idRemoteProtocol}")]
    [Authorize]
    public IActionResult GetGenerateShortcut([FromRoute] int idRemoteProtocol)
    {
        byte[] file = _shortcutService.GenerateShortcut(idRemoteProtocol);
        return File(file, "application/octet-stream", $"This-device");
    }
}