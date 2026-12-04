using SecurityFootage.Domain.Entities;
using SecurityFootage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SecurityFootage.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SecurityFootage.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace SecurityFootage.Infrastructure.Services
{
    public class EventProcessing
    {
        private readonly SecurityFootageDbContext _dbContext;
        private readonly SasUrlClient _sasUrlClient;
        private readonly IAuditLogService _logService;
        private readonly ILogger<EventProcessing> _logger;


        public EventProcessing(SecurityFootageDbContext dbContext, SasUrlClient sasUrlClient,
                               IAuditLogService logService, ILogger<EventProcessing> logger)

        {
            _dbContext = dbContext;
            _sasUrlClient = sasUrlClient;
            _logService = logService;
            _logger = logger;
        }

        public long AddAsync(Event _event, CancellationToken ct)
        {
            _dbContext.EventQueue.Add(_event);

            return _event.Id;
        }


        public async Task<Event?> GetEventAsync(CancellationToken ct)
        {

            return await _dbContext.EventQueue.OrderBy(e => e.CreatedAtUtc)
                                               .Where(e => e.Status == ProcessingStatus.Pending)
                                               .FirstOrDefaultAsync(ct);
        }

        public async Task<bool> ProcessEvent(CancellationToken ct)
        {
            string? sasUrl = null;

            var _event = await GetEventAsync(ct);

            if (_event is null)
            {
                return false;
            }

            _event.Status = ProcessingStatus.Processing;
            await _dbContext.SaveChangesAsync(ct);

            var footageInfo = await _dbContext.FootagesInfo.FirstOrDefaultAsync(fi => fi.LocationId == _event.LocationId, ct);

            if (footageInfo is null)
            {
                _event.Status = ProcessingStatus.FootageNotFound;

                _logService.AddAudit(new AuditLog
                {
                    UserId = _event.UserId,
                    LocationId = _event.LocationId,
                    Action = AuditAction.REQUEST_FOOTAGE,
                    Result = RequestResult.FootageNotFound,
                    Nickname = _event.Nickname,
                    CreatedAtUtc = DateTime.UtcNow
                });

                await _dbContext.SaveChangesAsync(ct);
            }
            else
            {
                try
                {
                    sasUrl = await _sasUrlClient.GetSasUrlAsync(footageInfo.BlobName, ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (OperationCanceledException ex)
                {
                    _logger.LogError(ex, "SAS request cancelled or timed out for event {EventId}.",
                                                                                        _event.Id);
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex,"SAS API request failed for event {EventId}.",
                                                                          _event.Id);
                }
                if (string.IsNullOrEmpty(sasUrl))
                {
                    _event.Status = ProcessingStatus.SasGenerationFailed;

                    _logService.AddAudit(new AuditLog
                    {
                        UserId = _event.UserId,
                        LocationId = _event.LocationId,
                        Action = AuditAction.REQUEST_FOOTAGE,
                        Result = RequestResult.SasGenerationFailed,
                        Nickname = _event.Nickname,
                        CreatedAtUtc = DateTime.UtcNow
                    });

                }
                else
                {
                    _event.SasUrl = sasUrl;
                    _event.Status = ProcessingStatus.Completed;
                }

            }
            
            await _dbContext.SaveChangesAsync(ct);
            return true;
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