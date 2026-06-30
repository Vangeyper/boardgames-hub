using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using BoardGamesHub.Infrastructure.Persistence.Context;

namespace BoardGamesHub.Infrastructure.Persistence.Context.SqlServer
{
  public class SqlServerDbContextFactory : IDesignTimeDbContextFactory<BoardGamesHubDbContext>
  {
    public BoardGamesHubDbContext CreateDbContext(string[] args)
    {
      var optionsBuilder = new DbContextOptionsBuilder<BoardGamesHubDbContext>();
      optionsBuilder.UseSqlServer("Server=.;Database=BoardGamesHub;Trusted_Connection=True;");

      return new BoardGamesHubDbContext(optionsBuilder.Options);
    }
  }
}

