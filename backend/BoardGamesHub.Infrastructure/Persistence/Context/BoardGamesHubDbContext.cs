using Microsoft.EntityFrameworkCore;
using BoardGamesHub.Domain.Entities;

namespace BoardGamesHub.Infrastructure.Persistence.Context
{
  public class BoardGamesHubDbContext : DbContext
  {
    public BoardGamesHubDbContext(DbContextOptions<BoardGamesHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Game> Games { get; set; }
  }
}
