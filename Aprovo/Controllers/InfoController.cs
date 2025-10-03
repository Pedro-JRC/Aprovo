using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Get()
    {
        var asm = Assembly.GetExecutingAssembly();
        var name = asm.GetName();
        var version = name.Version?.ToString();
        return Ok(new
        {
            App = name.Name,
            Version = version,
            Framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            OS = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
            TimeUtc = DateTimeOffset.UtcNow
        });
    }
}
