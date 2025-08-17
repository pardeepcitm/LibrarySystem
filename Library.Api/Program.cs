using Library.Api;
using Library.GrpcService;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = true;
});


// gRPC Client (with cert bypass for local dev only)
var grpcUrl = builder.Configuration["GrpcSettings:LibraryServiceUrl"];
builder.Services.AddGrpcClient<LibraryService.LibraryServiceClient>(o =>
    {
        o.Address = new Uri(grpcUrl);
    })
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new HttpClientHandler
        {
            // Accept any cert — only for development
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();