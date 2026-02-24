using Microsoft.EntityFrameworkCore;
using Chucks_Kitchen.Models;

// ==========================================
// 1. REGISTRATION PHASE (Adding the Parts)
// ==========================================
var builder = WebApplication.CreateBuilder(args);

// Add Controllers (This lets the app find your AuthController)
builder.Services.AddControllers();

// Add the Database (Using the In-Memory engine we installed)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ChuksKitchenDb"));

// Add Swagger (This is your testing dashboard)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==========================================
// 2. BUILD PHASE (Starting the Engine)
// ==========================================
var app = builder.Build();

// ==========================================
// 3. CONFIGURATION PHASE (The Rules of the Road)
// ==========================================

// Enable Swagger UI so you can test your APIs in the browser
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// This line connects your API routes (like /api/auth/register) to the app
app.MapControllers();

// Launch the application
app.Run();