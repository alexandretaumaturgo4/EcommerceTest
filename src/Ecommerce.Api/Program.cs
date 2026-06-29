using Ecommerce.Api.Configuration;
using Ecommerce.Application;
using Ecommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability();

builder.Services.AddApiServices();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

await app.ApplyMigrationsAsync();

app.UseApiPipeline();

app.Run();

// Exposto para os testes de integração (WebApplicationFactory<Program>).
public partial class Program { }
