using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;

namespace SecurityFootage.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    [Authorize]
    [RequiredScope("access_as_user")]
    public class AuthController : ControllerBase
    {
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                ObjectId = User.GetObjectId(),
                TenantId = User.GetTenantId(),
                Name = User.Identity?.Name
            });
        }
    }
}