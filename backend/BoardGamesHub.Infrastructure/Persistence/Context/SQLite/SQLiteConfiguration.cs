using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BoardGamesHub.Infrastructure.Persistence.Context;

namespace BoardGamesHub.Infrastructure.Persistence.Context.SQLite
{
  public static class SQLiteConfiguration
  {
    public static IServiceCollection AddSQLitePersistence(
        this IServiceCollection services,
        string connectionString)
    {
      services.AddDbContext<BoardGamesHubDbContext>(options =>
          options.UseSqlite(connectionString));

      return services;
    }
  }
}

