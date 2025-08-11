using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
[ApiController]
[Route("api/v{version:apiVersion}/posts")]
[ApiVersion(1.0)]
[ApiVersion(2.0)]
public class ApiVerionController : ControllerBase
{
    [HttpGet]
    [MapToApiVersion(1.0)]
    public IActionResult GetV1()
        => Ok(new { Version = "1.0", Message = "این نسخه 1.0 است" });

    [HttpGet]
    [MapToApiVersion(2.0)]
    public IActionResult GetV2()
        => Ok(new { Version = "2.0", Message = "این نسخه 2.0 است" });
}
