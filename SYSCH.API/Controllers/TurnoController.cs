using MediatR;
using Microsoft.AspNetCore.Mvc;
using SYSCH.Application.Features.Turno.Query;

namespace SYSCH.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TurnoController(IMediator _mediator) : ControllerBase
{

    [HttpGet("ListaTurno")]
    public async Task<IActionResult> ListaTurno()
    {
        return Ok(await _mediator.Send(new GetAllTurnoQuery()));
    }

    [HttpGet("ListaCatTurno")]
    public async Task<IActionResult> ListaCatTurno()
    {
        return Ok(await _mediator.Send(new GetAllCatTurnoQuery()));
    }

}
