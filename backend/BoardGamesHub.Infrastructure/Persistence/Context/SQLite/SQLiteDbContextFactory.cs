using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using BoardGamesHub.Infrastructure.Persistence.Context;

namespace BoardGamesHub.Infrastructure.Persistence.Context.SQLite
{
  public class SQLiteDbContextFactory : IDesignTimeDbContextFactory<BoardGamesHubDbContext>
  {
    public BoardGamesHubDbContext CreateDbContext(string[] args)
    {
      var optionsBuilder = new DbContextOptionsBuilder<BoardGamesHubDbContext>();
      optionsBuilder.UseSqlite("Data Source=boardgameshub.db");

      return new BoardGamesHubDbContext(optionsBuilder.Options);
    }
  }
}

