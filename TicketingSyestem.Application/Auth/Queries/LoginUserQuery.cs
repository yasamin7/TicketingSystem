using MediatR;

namespace TicketingSystem.Application.Auth.Queries
{
    public record LoginUserQuery(string Email, string Password) : IRequest<string>;
}
