using SecurityFootage.Domain.Entities;
using SecurityFootage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SecurityFootage.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SecurityFootage.Domain.Interfaces;

namespace SecurityFootage.Infrastructure.Services
{
    public class EventProcessing
    {
        private readonly SecurityFootageDbContext _dbContext;
        private readonly SasUrlClient _sasUrlClient;
        private readonly IAuditLogService _logService;

        public EventProcessing(SecurityFootageDbContext dbContext, SasUrlClient sasUrlClient, IAuditLogService logService)

        {
            _dbContext = dbContext;
            _sasUrlClient = sasUrlClient;
            _logService = logService;
        }

        public async Task<long> AddAsync(Event _event, CancellationToken ct)
        {
            _dbContext.EventQueue.Add(_event);
            await _dbContext.SaveChangesAsync(ct);
            
            return _event.Id;
        }


        public async Task<Event?> GetEventAsync(CancellationToken ct)
        {

            return await _dbContext.EventQueue.OrderBy(e => e.CreatedAtUtc)
                                               .Where(e => e.Status == ProcessingStatus.Pending)
                                               .FirstOrDefaultAsync(ct);
        }

        public async Task ProcessEvent(CancellationToken ct)
        {
            string? sasUrl = null;

            var nextEvent = await GetEventAsync(ct);

            if (nextEvent != null)
            {
                nextEvent.Status = ProcessingStatus.Processing;
                await _dbContext.SaveChangesAsync(ct);

                var footageInfo = await _dbContext.FootagesInfo.FirstOrDefaultAsync(fi => fi.LocationId == nextEvent.LocationId);

                if (footageInfo is null)
                {
                    nextEvent.ErrorMessage = RequestResult.FootageNotFound;
                    nextEvent.Status = ProcessingStatus.Failed;

                    _logService.AddAudit(new AuditLog
                    {
                        UserId = nextEvent.UserId,
                        LocationId = nextEvent.LocationId,
                        Action = AuditAction.REQUEST_FOOTAGE,
                        Result = RequestResult.FootageNotFound,
                        Nickname = nextEvent.Nickname,
                        CreatedAtUtc = DateTime.UtcNow
                    });

                    await _dbContext.SaveChangesAsync(ct);
                }
                else
                {
                    try
                    {
                        sasUrl = await _sasUrlClient.GetSasUrlAsync(footageInfo.BlobName, ct);

                        if (string.IsNullOrEmpty(sasUrl))
                        {
                            nextEvent.Status = ProcessingStatus.Failed;
                            nextEvent.ErrorMessage = RequestResult.SasGenerationFailed;

                            _logService.AddAudit(new AuditLog
                            {
                                UserId = nextEvent.UserId,
                                LocationId = nextEvent.LocationId,
                                Action = AuditAction.REQUEST_FOOTAGE,
                                Result = RequestResult.SasGenerationFailed,
                                Nickname = nextEvent.Nickname,
                                CreatedAtUtc = DateTime.UtcNow
                            });

                        }
                        else
                        {
                            nextEvent.SasUrl = sasUrl;
                            nextEvent.Status = ProcessingStatus.Completed;

                            await _dbContext.SaveChangesAsync(ct);
                        }

                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                        throw;
                    }

                    await _dbContext.SaveChangesAsync(ct);
                }

            }


        }

        public async Task<bool> ClearEvent(long id, CancellationToken ct)
        {
            var currentEvent = await _dbContext.EventQueue.FindAsync(id, ct);

            if (currentEvent != null)
            {
                _dbContext.EventQueue.Remove(currentEvent);
                await _dbContext.SaveChangesAsync(ct);
                return true;
            }

            return false;

        }


    }




}