using device_warden_srv.model;
using device_warden.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.controller;

[ApiController]
[Route("/remote-protocol")]
public class RemoteProtocolContoller : ControllerBase
{
    private readonly IRemoteProtocolService _remoteProtocolService;

    public RemoteProtocolContoller(IRemoteProtocolService remoteProtocolService)
    {
        _remoteProtocolService = remoteProtocolService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetRemoteProtocols()
    {
        List<RemoteProtocol> remoteProtocols = await _remoteProtocolService.GetRemoteProtocols();
        return Ok(remoteProtocols);
    }

}