using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BoardGamesHub.Infrastructure.Persistence.Context;

namespace BoardGamesHub.Infrastructure.Persistence.Context.SqlServer
{
  public static class SqlServerConfiguration
  {
    public static IServiceCollection AddSqlServerPersistence(
        this IServiceCollection services,
        string connectionString)
    {
      services.AddDbContext<BoardGamesHubDbContext>(options =>
          options.UseSqlServer(connectionString));

      return services;
    }
  }
}
