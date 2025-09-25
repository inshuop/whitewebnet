using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Whiteweb6.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Swagger (API docs)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Add DbContext with SQL Server


// Enable CORS if React frontend makes API calls
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// Swagger available in all environments (optional)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection(); // works if SSL is enabled in Plesk

app.UseStaticFiles(); // 👈 serve React build from wwwroot

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// 👇 fallback to React index.html for client-side routing
app.MapFallbackToFile("index.html");

app.Run();
