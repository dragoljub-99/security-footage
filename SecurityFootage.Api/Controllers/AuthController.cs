using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;
using SecurityFootage.Domain.Interfaces;
using SecurityFootage.Domain.Entities;

namespace SecurityFootage.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    [Authorize]
    [RequiredScope("access_as_user")]
    public class AuthController : ControllerBase
    {

        private readonly IFootageAccessService _footageAccessService;

        public AuthController(IFootageAccessService footageAccessService)
        {
            _footageAccessService = footageAccessService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            if (!Guid.TryParse(User.GetObjectId(), out Guid objectId) || 
                !Guid.TryParse(User.GetTenantId(), out Guid tenandId))
            {
                return Forbid();
            }

            var user = await _footageAccessService.GetUserByEntraIdentityAsync(objectId, tenandId, ct);

            if (user is null)
            {
                return Forbid();
            }

            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                UserId = user.Id,
                Nickname = user.Nickname,
                ObjectId = User.GetObjectId(),
                TenantId = User.GetTenantId(),
                
            });
        }
    }
}