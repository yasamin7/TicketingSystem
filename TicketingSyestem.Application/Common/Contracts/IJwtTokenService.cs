using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Common.Contracts
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
