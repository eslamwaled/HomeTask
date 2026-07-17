using Task28Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

app.UseApplicationPipeline();

app.Run();

/// <summary>
/// Partial <c>Program</c> declaration exposing the entry point to <c>WebApplicationFactory</c>
/// for integration testing.
/// </summary>
public partial class Program { }
