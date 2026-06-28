using BoardGamesHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGamesHub.Domain.Repositories
{
  public interface IGameRepository
  {
    Task<IEnumerable<Game>> GetAllAsync();
  }

}
