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

        var builder = new DbContextOptionsBuilder<MusharakaDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new MusharakaDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Musharaka.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
