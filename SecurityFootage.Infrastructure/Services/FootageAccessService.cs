using Microsoft.EntityFrameworkCore;
using SecurityFootage.Infrastructure.Persistence;
using SecurityFootage.Domain.Entities;
using SecurityFootage.Domain;
using SecurityFootage.Domain.Interfaces;
using SecurityFootage.Domain.Results;
using SecurityFootage.Infrastructure.Services;

namespace SecurityFootage.Infrastructure.Services
{
    public class FootageAccessService : IFootageAccessService
    {
        private readonly SecurityFootageDbContext _dbContext;
        private readonly IAuditLogService _logsServices;
        private readonly EventProcessing _eventProcessingService;

        public FootageAccessService(SecurityFootageDbContext dbContext, IAuditLogService logsServices,
                                    EventProcessing eventProcessing)
        {
            _dbContext = dbContext;
            _logsServices = logsServices;
            _eventProcessingService = eventProcessing;
        }

        public async Task<CreateUserResult> CreateUserAsync(User requestedUser, string nickName, CancellationToken ct)
        {
            DateTime now = DateTime.UtcNow;
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Nickname == nickName, ct);

            if (user == null)
            {
                var log = new AuditLog
                {
                    Action = AuditAction.CREATEUSER,
                    Result = RequestResult.InvalidUser,
                    Nickname = nickName,
                    CreatedAtUtc = now
                };
                _logsServices.AddAudit(log);
                await _dbContext.SaveChangesAsync(ct);
                return new CreateUserResult(RequestResult.InvalidUser, null);
            }

            var isUserExist = await _dbContext.Users.AnyAsync(u => u.Nickname == requestedUser.Nickname, ct);

            if (isUserExist)
            {
                var log = new AuditLog
                {
                    Action = AuditAction.CREATEUSER,
                    Result = RequestResult.Conflict,
                    Nickname = nickName,
                    CreatedAtUtc = now
                };
                _logsServices.AddAudit(log);
                await _dbContext.SaveChangesAsync(ct);
                return new CreateUserResult(RequestResult.Conflict, null);
            }
            var newUser = new User
            {
                Nickname = requestedUser.Nickname,
                CreatedAtUtc = now
            };

            _dbContext.Users.Add(newUser);

            _logsServices.AddAudit(new AuditLog
            {
                UserId = user.Id,
                Action = AuditAction.CREATEUSER,
                Result = RequestResult.Success,
                Nickname = nickName,
                CreatedAtUtc = now
            });

            await _dbContext.SaveChangesAsync(ct);

            return new CreateUserResult(RequestResult.Success, newUser);
        }

        public async Task<FootageAccessResponse> RequestFootageAccessAsync(Location requestedLocation, string nickName, CancellationToken ct)
        {

            Location? savedLocation = null;
            Event? createdEvent = null;

            RequestResult result = RequestResult.InvalidUser;

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Nickname == nickName, ct);

            if (user != null)
            {
                result = RequestResult.InvalidAccess;

                savedLocation = await _dbContext.Locations.FirstOrDefaultAsync(l =>
                                                            l.Country == requestedLocation.Country &&
                                                            l.City == requestedLocation.City, ct);

                if (savedLocation == null)
                {
                    result = RequestResult.LocationNotFound;
                }
                else
                {
                    bool hasAccess = await _dbContext.UserAccesses.AnyAsync(ua =>
                                               ua.UserId == user.Id &&
                                               ua.LocationId == savedLocation.Id, ct);

                    if (hasAccess)
                    {

                        createdEvent = _eventProcessingService.Add(new Event
                        {
                            UserId = user.Id,
                            Nickname = nickName,
                            LocationId = savedLocation.Id,                   
                            CreatedAtUtc = DateTime.UtcNow,
                            Status = ProcessingStatus.Pending
                        });
                        
                        result = RequestResult.JobCreated;

                    }
                }
            }

            _logsServices.AddAudit(new AuditLog
            {
                UserId = user?.Id,
                LocationId = savedLocation?.Id,
                Action = AuditAction.REQUEST_FOOTAGE,
                Result = result,
                Nickname = user?.Nickname,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync(ct);

           return new FootageAccessResponse(result, createdEvent?.Id);
        }

        public async Task<Event?> GetEventAsync(long Id, CancellationToken ct)
        {
            var _event = await _dbContext.Events.FirstOrDefaultAsync(e => e.Id == Id, ct);

            if (_event != null)
            {
                return _event;
            }

            return null;
        } 

        public async Task<User?> GetUserByEntraIdentityAsync(Guid objectId, Guid tenantId, CancellationToken ct)
        {
            return await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.EntraObjectId == objectId && 
                                                                                  u.EntraTenantId == tenantId, ct);
        }


        public async Task<User?> GetUserByNicknameAsync(string nickName, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Nickname == nickName, ct);
        }


    }
}