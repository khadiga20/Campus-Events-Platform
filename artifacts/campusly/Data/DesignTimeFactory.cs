using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Campusly.Data;

public class DesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // EF tooling must use the same local settings as the running application.
        // Support both solution-root terminal commands and Visual Studio's project directory.
        var directory = Directory.GetCurrentDirectory();
        var projectDirectory = File.Exists(Path.Combine(directory, "Campusly.csproj"))
            ? directory : Path.Combine(directory, "artifacts", "campusly");
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(projectDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);
        if (environment == "Development") configuration.AddUserSecrets<AppDbContext>(optional: true);
        var settings = configuration.AddEnvironmentVariables().AddCommandLine(args).Build();
        var connection = settings.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection in appsettings.Development.json or local .NET User Secrets.");
        // Generating migration files does not connect to SQL Server.
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options;
        return new AppDbContext(options);
    }
}
