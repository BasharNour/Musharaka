using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Musharaka.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class MusharakaDbContextFactory : IDesignTimeDbContextFactory<MusharakaDbContext>
{
    public MusharakaDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        MusharakaEfCoreEntityExtensionMappings.Configure();

        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:Default is missing. Check src/Musharaka.DbMigrator/appsettings.json.");
        }

        var builder = new DbContextOptionsBuilder<MusharakaDbContext>()
            .UseSqlServer(connectionString);
        
        return new MusharakaDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var settingsPath = FindDbMigratorSettingsDirectory();

        var builder = new ConfigurationBuilder()
            .SetBasePath(settingsPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.secrets.json", optional: true)
            .AddEnvironmentVariables();

        return builder.Build();
    }

    private static string FindDbMigratorSettingsDirectory()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory != null)
        {
            var srcCandidate = Path.Combine(directory.FullName, "src", "Musharaka.DbMigrator");
            if (File.Exists(Path.Combine(srcCandidate, "appsettings.json")))
            {
                return srcCandidate;
            }

            var siblingCandidate = Path.Combine(directory.FullName, "Musharaka.DbMigrator");
            if (File.Exists(Path.Combine(siblingCandidate, "appsettings.json")))
            {
                return siblingCandidate;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate Musharaka.DbMigrator/appsettings.json.");
    }
}
