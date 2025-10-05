using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Application.Auth.Commands;
using TicketingSystem.Application.Auth.Queries;

namespace TicketingSystem.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserQuery query)
        {
            var token = await _mediator.Send(query);
            return Ok(new { token });
        }
    }
}
