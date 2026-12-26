using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using SecurityFootage.Infrastructure.Services;
using SecurityFootage.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<EventWorker>();
builder.Services.AddHttpClient<SasUrlClient>(client =>
{
    string baseUrl = builder.Configuration["GenerateSasUrl:BaseUrl"]
                     ?? throw new InvalidOperationException("Base url is not configured");

    client.BaseAddress = new Uri(baseUrl);

    string? functionKey = builder.Configuration["GenerateSasUrl:FunctionKey"];

    if (!string.IsNullOrWhiteSpace(functionKey))
    {
        client.DefaultRequestHeaders.Add("x-functions-key", functionKey);
    }
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
var app = builder.Build();


app.UseWhen(context => context.Request.Path.StartsWithSegments("/openapi"),
            branch => branch.UseHttpsRedirection());

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseSwagger(options =>
    {
        options.RouteTemplate = "openapi/{documentName}.json";
        options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
    });
}

app.MapControllers();

app.MapGet("/health", () => Results.Ok("API is running"));



app.Run();
