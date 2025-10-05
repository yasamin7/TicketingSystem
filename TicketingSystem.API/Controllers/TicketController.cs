using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Application.Tickets.Commands;
using TicketingSystem.Application.Tickets.Queries;

namespace TicketingSystem.API.Controllers
{
    [ApiController]
    public class TicketController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

    
        [HttpPost("/tickets")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create([FromBody] CreateTicketCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { id });
        }

        [HttpGet("/tickets/my")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Get()
        {
            var query = new GetMyTicketsQuery();
            var tickets = await _mediator.Send(query);
            return Ok(tickets);
        }

        [HttpGet("/tickets")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetTicketsQuery();
            var tickets = await _mediator.Send(query);
            return Ok(tickets);
        }

        [HttpPut("/tickets/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] string status)
        {
            var result = await _mediator.Send(new UpdateTicketCommand(id,status));
            return Ok(result);
        }

        [HttpGet("/tickets/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTicketsByStatus([FromQuery] GetTicketsByStatusQuery query)
        {
            var total = await _mediator.Send(query);
            return Ok(total);
        }

        [HttpGet("/tickets/{id}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> GetTicketsDetail([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new GetTicketDetailQuery(id));
            return Ok(result);
        }

        [HttpDelete("/tickets/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new DeleteTicketCommand(id));
            return Ok(result);
        }
    }
}
