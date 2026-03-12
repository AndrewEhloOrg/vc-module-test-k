using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestK.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestK.Web.Controllers.Api;

[Authorize]
[Route("api/test-k")]
public class TestKController : Controller
{
    // GET: api/test-k
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
