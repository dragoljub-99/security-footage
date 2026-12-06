using Microsoft.AspNetCore.Mvc;
using SecurityFootage.Domain;
using SecurityFootage.Domain.Entities;
using SecurityFootage.Domain.Interfaces;
using SecurityFootage.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using SecurityFootage.Domain.Results;

namespace SecurityFootage.Api.Controllers
{
    [ApiController]
    [Route("footageaccess")]
    public class FootageAccessController : ControllerBase
    {
        private readonly IFootageAccessService _footageService;

        public FootageAccessController(IFootageAccessService footageAccessService)
        {
            _footageService = footageAccessService;
        }

        [HttpPost("retrieve")]
        public async Task<ActionResult<FootageAccessResponse>> Retrieve([FromBody] FootageRequestDto dto,
                                                  [FromHeader(Name = "NickName")] string nickName,
                                                  CancellationToken ct)
        {
            var location = new Location
            {
                Country = dto.Country,
                City = dto.City
            };

            var result = await _footageService.RequestFootageAccessAsync(location, nickName, ct);

            if (result.Result == RequestResult.InvalidUser)
            {
                return Unauthorized(result);
            }
            if (result.Result == RequestResult.InvalidAccess)
            {
                return StatusCode(StatusCodes.Status403Forbidden, result);
            }
            if (result.Result == RequestResult.LocationNotFound)
            {
                return BadRequest(result);
            }
            if (result.Result == RequestResult.EventCreated)
            {
                return AcceptedAtAction(nameof(FootageResponse), new { id = result.JobId }, new
                {
                    JobId = result.JobId,
                    Result = result.Result
                });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new FootageAccessResponse(RequestResult.UnexpectedError, null));
        }
        [HttpGet("{id:long}")]//requestId
        public async Task<ActionResult<FootageRequestStatusResponse>> FootageResponse([FromRoute] long id, CancellationToken ct)
        {
            var job = await _footageService.GetEventAsync(id, ct);

            if (job is null)
            {
                return NotFound();
            }

            return Ok(new FootageRequestStatusResponse
            {
                Id = job.Id,
                Status = job.Status,
                SasUrl = job.SasUrl
            });
        }


        [HttpPost("create")]
        public async Task<ActionResult<UserCreatedDto>> Create([FromBody] UserCreateDto dto,
                                                               [FromHeader(Name = "NickName")] string nickName,
                                                               CancellationToken ct)
        {
            var user = new User
            {
                Nickname = dto.NickName
            };

            var result = await _footageService.CreateUserAsync(user, nickName, ct);

            if (result.Result == RequestResult.InvalidUser)
            {
                return Unauthorized();
            }
            if (result.Result == RequestResult.Conflict)
            {
                return Conflict(new
                {
                    message = "A user with this nickname already exist!"
                });
            }
            if (result.Result != RequestResult.Success || result.User == null)
            {
                return Problem(statusCode: StatusCodes.Status500InternalServerError,
                               title: "Unexpected user creation result");
            }

            var response = new UserCreatedDto(result.User.Id, result.User.Nickname, result.User.CreatedAtUtc);

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}