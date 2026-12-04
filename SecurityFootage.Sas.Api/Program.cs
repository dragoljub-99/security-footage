using SecurityFootage.Sas.Infrastructure.Services;
using SecurityFootage.Sas.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<ISasService, SasService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/footage/downloadUrl/{blobName}", async (string blobName, ISasService _sasService, CancellationToken ct) =>
{
    try
    {
        string url = await _sasService.GenerateDownloadUrlAsync(blobName, ct);

        return Results.Ok(new { downloadUrl = url });
    }
    catch (FileNotFoundException ex)
    {
        return Results.NotFound(new {message = ex.Message});
    }


});

app.Run();


