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
            if (result.Result == RequestResult.JobCreated)
            {
                return AcceptedAtAction(nameof(RequestStatus), new { requestId = result.JobId }, new
                {
                    JobId = result.JobId,
                    Result = result.Result
                });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new FootageAccessResponse(RequestResult.UnexpectedError, null));
        }
        [HttpGet("{requestId:long}")]
        public async Task<ActionResult<FootageRequestStatusResponse>> RequestStatus([FromRoute] long requestId, CancellationToken ct)
        {
            var _event = await _footageService.GetEventAsync(requestId, ct);

            if (_event is null)
            {
                return NotFound();
            }

            return Ok(new FootageRequestStatusResponse
            {
                Id = _event.Id,
                Status = _event.Status,
                SasUrl = _event.SasUrl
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