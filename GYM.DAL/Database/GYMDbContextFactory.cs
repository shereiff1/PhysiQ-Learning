using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace GYM.DAL.Database
{
    public class GYMDbContextFactory : IDesignTimeDbContextFactory<GYMDbContext>
    {
        public GYMDbContext CreateDbContext(string[] args)
        {
            // Load configuration (points to appsettings.json)
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<GYMDbContext>();
            var connectionString = configuration.GetConnectionString("defaultConnection");

            optionsBuilder.UseSqlServer(connectionString);

            return new GYMDbContext(optionsBuilder.Options);
        }
    }
}