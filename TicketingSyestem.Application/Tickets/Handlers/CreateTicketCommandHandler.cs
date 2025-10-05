using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Commands;
using TicketingSystem.Domain.Entities;
using static TicketingSystem.Domain.Enums;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class CreateTicketCommandHandler(IAppDbContext context, IAuthService authService) : IRequestHandler<CreateTicketCommand, Guid>
    {
        private readonly IAppDbContext _context = context;
        private readonly IAuthService _authService = authService;
        public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            if (await _context.Tickets.AnyAsync(u => u.Title == request.Title, cancellationToken))
                throw new Exception("Ticket already exists.");

            var ticket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                CreatedAt = DateTime.Now,
                Priority = (Priority)Enum.Parse(typeof(Priority), request.Priority),
                CreatedByUserId = Guid.Parse(_authService.GetUserId()),
                AssignedToUserId = request.AssignToAdmin
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync(cancellationToken);

            return ticket.Id;
        }
    }
}
