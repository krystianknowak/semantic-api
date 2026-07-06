using Microsoft.EntityFrameworkCore;
using semantic_api.Configuration;
using semantic_api.Data;

// Load .env file if it exists
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

// Load database settings and register as a singleton
var dbSettings = DatabaseSettings.LoadFromEnvironment();
builder.Services.AddSingleton(dbSettings);

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(dbSettings.ConnectionString));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Automatically apply migrations on startup in development mode
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

