using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SecurityFootage.Sas.Infrastructure.Services;

namespace SecurityFootage.Functions;

public class GenerateSasUrlFunction
{
    private readonly SasService _sasService;
    private readonly ILogger<GenerateSasUrlFunction> _logger;

    public GenerateSasUrlFunction(
        SasService sasService,
        ILogger<GenerateSasUrlFunction> logger)
    {
        _sasService = sasService;
        _logger = logger;
    }

    [Function("GenerateSasUrlFunction")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route = "footage/downloadUrl/{blobName}")]
        HttpRequest req,
        string blobName,
        CancellationToken ct)
    {
        try
        {
            string url = await _sasService
                .GenerateDownloadUrlAsync(blobName, ct);

            return new OkObjectResult(new
            {
                downloadUrl = url
            });
        }
        catch (FileNotFoundException ex)
        {
            _logger.LogWarning(ex, "Requested blob was not found.");

            return new NotFoundObjectResult(new
            {
                message = ex.Message
            });
        }
    }
}