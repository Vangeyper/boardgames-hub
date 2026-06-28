using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGamesHub.Domain.Entities
{
  public class Game
  {
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Genre { get; set; }
    public int Year { get; set; }
  }

}
