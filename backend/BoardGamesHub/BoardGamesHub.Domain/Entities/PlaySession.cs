using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGamesHub.Domain.Entities
{
    public class PlaySession
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
