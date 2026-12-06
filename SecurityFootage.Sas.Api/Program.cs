using SecurityFootage.Sas.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<SasService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/footage/downloadUrl/{blobName}", async (string blobName, SasService _sasService, CancellationToken ct) =>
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


