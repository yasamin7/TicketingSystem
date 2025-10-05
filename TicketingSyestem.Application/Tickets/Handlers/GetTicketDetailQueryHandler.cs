using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Queries;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class GetTicketDetailQueryHandler : IRequestHandler<GetTicketDetailQuery, Ticket>
    {
        private readonly IAppDbContext _context;
        private readonly IAuthService _authService;
        private readonly Dictionary<string, Func<Guid, GetTicketDetailQuery, CancellationToken, Task<Ticket>>> _handlers;

        public GetTicketDetailQueryHandler(IAppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;

            _handlers = new Dictionary<string, Func<Guid, GetTicketDetailQuery, CancellationToken, Task<Ticket>>>
            {
                ["Employee"] = EmployeeHandlerAsync,
                ["Admin"] = AdminHandlerAsync
            };
        }

        public async Task<Ticket> Handle(GetTicketDetailQuery request, CancellationToken cancellationToken)
        {
            var role = _authService.GetUserRole();
            var userId = Guid.Parse(_authService.GetUserId());

            if (_handlers.TryGetValue(role, out var func))
            {
                return await func(userId, request, cancellationToken);
            }

            return null;
        }

        private Task<Ticket> EmployeeHandlerAsync(Guid userId, GetTicketDetailQuery request, CancellationToken ct) =>
     _context.Tickets
         .Where(t => t.CreatedByUserId == userId && t.Id == request.Id)
         .FirstOrDefaultAsync(ct)!;

        private Task<Ticket> AdminHandlerAsync(Guid userId, GetTicketDetailQuery request, CancellationToken ct) =>
            _context.Tickets
                .Where(t => t.AssignedToUserId == userId && t.Id == request.Id)
                .FirstOrDefaultAsync(ct)!;
    }
}
