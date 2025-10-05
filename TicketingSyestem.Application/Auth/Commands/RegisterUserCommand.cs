using MediatR;

namespace TicketingSystem.Application.Auth.Commands
{
    public record RegisterUserCommand(string Email, string FullName, string Password, string Role) : IRequest<string>;
}
