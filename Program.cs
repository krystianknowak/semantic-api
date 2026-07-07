using Microsoft.EntityFrameworkCore;
using semantic_api.Configuration;
using semantic_api.Data;
using semantic_api.Repositories;
using semantic_api.Services;

// Load .env file if it exists
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

// Load database settings and register as a singleton
var dbSettings = DatabaseSettings.LoadFromEnvironment();
builder.Services.AddSingleton(dbSettings);

// Add DbContext
// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(dbSettings.ConnectionString, o => o.UseVector()));


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddHttpClient<IOllamaEmbeddingService, OllamaEmbeddingService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434/");
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();

    var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();
    seeder.Seed();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

