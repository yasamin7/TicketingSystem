using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Commands;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class DeleteTicketCommandHandler(IAppDbContext context) : IRequestHandler<DeleteTicketCommand, bool>
    {
        private readonly IAppDbContext _context = context;

        public async Task<bool> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
        {
            if (!await _context.Tickets.AnyAsync(u => u.Id == request.Id, cancellationToken))
                throw new Exception("Ticket doesn't exists.");

            var ticket = await _context.Tickets.Where(t => t.Id == request.Id).FirstOrDefaultAsync(cancellationToken);

            _context.Tickets.Remove(ticket);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
