using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Commands;
using static TicketingSystem.Domain.Enums;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class UpdateTicketCommandHandler(IAppDbContext context) : IRequestHandler<UpdateTicketCommand, bool>
    {
        private readonly IAppDbContext _context = context;
        public async Task<bool> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
        {
            if (!await _context.Tickets.AnyAsync(t => t.Id == request.Id, cancellationToken))
                throw new Exception("Ticket does not exists.");

            var ticket = await _context.Tickets.Where(t => t.Id == request.Id).FirstOrDefaultAsync(cancellationToken);

            ticket.Status = (Status)Enum.Parse(typeof(Status), request.Status);
            ticket.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
