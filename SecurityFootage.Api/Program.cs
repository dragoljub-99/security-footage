using System.Text.Json.Serialization;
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
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
var app = builder.Build();

app.MapControllers();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();


app.Run();
