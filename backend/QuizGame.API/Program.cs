using QuizGame.API.Data;
using QuizGame.API.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Configure MongoDB settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDB"));

// Add MongoDB Context
builder.Services.AddSingleton<IMongoDbContext, MongoDbContext>();

// Add services to the container
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IPerformanceService, PerformanceService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<DbSeeder>();
builder.Services.AddControllers();
// builder.Services.AddOpenApi();

// Add CORS - MUST be before app.Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policyBuilder =>
        {
            // Allow any origin from localhost (any port) for development
            policyBuilder
                .SetIsOriginAllowed(origin =>
                {
                    if (string.IsNullOrEmpty(origin)) return false;
                    try
                    {
                        var uri = new Uri(origin);
                        return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase);
                    }
                    catch
                    {
                        return false;
                    }
                })
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
});

var app = builder.Build();

// Seed MongoDB database with initial data
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
    try
    {
        await seeder.SeedAsync();
        Console.WriteLine("✅ MongoDB seeded with initial data");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error seeding database: {ex.Message}");
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
}

// Apply CORS BEFORE other middleware
app.UseCors("AllowAngular");

// Don't redirect to HTTPS in development
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/api/health", () => new { status = "ok", message = "API is running!" });

try
{
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Fatal error: {ex}");
    throw;
}
