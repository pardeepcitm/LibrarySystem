using Library.Data;
using Library.Data.Interfaces;
using Library.Data.MongoRepositories;
using Library.GrpcService.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// MongoDB setup
var settings = builder.Configuration.GetSection("DataSettings").Get<DataSettings>();
var mongoClient = new MongoClient(settings.ConnectionString);
var database = mongoClient.GetDatabase(settings.DatabaseName);

builder.Services.AddSingleton<IMongoDatabase>(database);
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowerRepository, BorrowerRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

builder.Services.AddGrpc();


var app = builder.Build();

app.MapGrpcService<LibraryGrpcService>();
app.MapGet("/", () => "Library gRPC Service is running.");

app.Run();