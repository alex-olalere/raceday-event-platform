using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RaceDay___MS.Data;
using RaceDay___MS.Services;

namespace RaceDay___MS___UnitTests.UnitTestHelpers
{
    public class RaceDayFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"RaceDayTests-{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Remove the SQL Server registration
                services.RemoveAll<DbContextOptions<RaceDayDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<RaceDayDbContext>>();

                services.AddDbContext<RaceDayDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
