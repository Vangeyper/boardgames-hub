using BoardGamesHub.Domain.Entities;
using BoardGamesHub.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGamesHub.Application.UseCases.Games.Queries
{
  public class GetGamesQueryHandler : IRequestHandler<GetGamesQuery, IEnumerable<Game>>
  {
    private readonly IGameRepository _repository;

    public GetGamesQueryHandler(IGameRepository repository)
    {
      _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IEnumerable<Game>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
    {
      return await _repository.GetAllAsync().ConfigureAwait(false);
    }
  }

}
