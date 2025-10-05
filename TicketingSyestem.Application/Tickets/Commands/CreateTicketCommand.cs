using MediatR;

namespace TicketingSystem.Application.Tickets.Commands
{
    public record CreateTicketCommand(string Title, string Description, string Priority, Guid? AssignToAdmin) : IRequest<Guid>;
}
