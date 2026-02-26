using AgroSolutions.Sensor.WebApi.Interfaces;
using AgroSolutions.Sensor.WebApi.Services;
using Amazon.SQS;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQS LocalStack + publisher
builder.Services.AddSingleton<IAmazonSQS>(_ =>
{
    var cfg = builder.Configuration.GetSection("Aws");
    var serviceUrl = cfg["ServiceUrl"] ?? "http://localhost:4566";
    var region = cfg["Region"] ?? "us-east-1";

    var sqsConfig = new AmazonSQSConfig
    {
        ServiceURL = serviceUrl,
        AuthenticationRegion = region
    };

    return new AmazonSQSClient("test", "test", sqsConfig);
});

builder.Services.AddScoped<ISensorQueuePublisher, SensorQueuePublisher>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();