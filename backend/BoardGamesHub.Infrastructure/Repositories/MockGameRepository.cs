using BoardGamesHub.Domain.Entities;
using BoardGamesHub.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGamesHub.Infrastructure.Repositories
{
  public class MockGameRepository : IGameRepository
  {
    private readonly List<Game> _games = new()
    {
        new Game { Id = 1, Title = "Catan", Genre = "Strategy", Year = 1995 },
        new Game { Id = 2, Title = "Carcassonne", Genre = "Tile", Year = 2000 },
        new Game { Id = 3, Title = "Terraforming Mars", Genre = "Engine Building", Year = 2016 }
    };

    public Task<IEnumerable<Game>> GetAllAsync()
    {
      return Task.FromResult(_games.AsEnumerable());
    }
  }

}
