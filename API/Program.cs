using API.Infrastructure.Extensions;
using API.Repository.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(opt =>
        {
            var dataPath = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dataPath);

            var dbPath = Path.Combine(dataPath, "pit.db");
            
            opt.UseSqlite($"Data Source={dbPath}");
        });
        
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddRepositories();
        builder.Services.AddServices();
        builder.Services.AddPasswordEncryptors();
        
        builder.Services.AddControllers();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapControllers();
        
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }
        
        app.Run();
    }
}