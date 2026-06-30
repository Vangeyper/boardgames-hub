using BoardGamesHub.Application.UseCases.Games.Queries;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace BoardGamesHub.Api.Controllers
{
  [ApiController]
  [Route("games")]
  internal class GamesController : ControllerBase
  {
    private readonly IMediator _mediator;

    public GamesController(IMediator mediator)
    {
      _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetGames()
    {
      var result = await _mediator.Send(new GetGamesQuery()).ConfigureAwait(false);
      return Ok(result);
    }
  }

}
