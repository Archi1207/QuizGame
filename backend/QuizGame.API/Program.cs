using QuizGame.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IPerformanceService, PerformanceService>();
builder.Services.AddControllers();
// builder.Services.AddOpenApi();

// Add CORS - MUST be before app.Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
        });
});

var app = builder.Build();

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
