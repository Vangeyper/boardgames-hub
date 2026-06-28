using System;
using System.Collections.Generic;
using System.Text;
using BoardGamesHub.Domain.Entities;
using MediatR;

namespace BoardGamesHub.Application.UseCases.Games
{
  public class GetGamesQuery : IRequest<IEnumerable<Game>> { }

}
