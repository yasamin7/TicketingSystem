

namespace TicketingSystem.Application.Common.Contracts
{
    public interface IAuthService
    {
        public string GetUserId();
        public string GetUserRole();
    }
}
