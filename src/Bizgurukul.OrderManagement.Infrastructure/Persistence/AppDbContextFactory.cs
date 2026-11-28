
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Bizgurukul.OrderManagement.Infrastructure.Persistence;

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();

        // Support both solution-root and API-project working directories.
        var apiProjectPath = File.Exists(
            Path.Combine(currentDirectory, "appsettings.json"))
            ? currentDirectory
            : Path.Combine(
                currentDirectory,
                "src",
                "Bizgurukul.OrderManagement.API");

        if (!File.Exists(Path.Combine(apiProjectPath, "appsettings.json")))
        {
            throw new DirectoryNotFoundException(
                $"API configuration directory not found: {apiProjectPath}");
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets(
                "b0953741-2287-4ac4-9da4-3b6499a68840")
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string was not found.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
