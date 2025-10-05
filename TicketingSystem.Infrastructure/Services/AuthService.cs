
using Microsoft.AspNetCore.Http;
using TicketingSystem.Application.Common.Contracts;

namespace TicketingSystem.Infrastructure.Services
{
    public class AuthService(IHttpContextAccessor httpContextAccessor) : IAuthService
    {

        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public string GetUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }
        public string GetUserRole()
        {
            var role = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            return role;
        }
    }
}
