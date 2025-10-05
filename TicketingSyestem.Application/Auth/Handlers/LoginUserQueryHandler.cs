using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using TicketingSystem.Application.Auth.Queries;
using TicketingSystem.Application.Common.Contracts;

namespace TicketingSystem.Application.Auth.Handlers
{
    public class LoginUserQueryHandler(IAppDbContext context, IJwtTokenService jwt) : IRequestHandler<LoginUserQuery, string>
    {

        private readonly IAppDbContext _context = context;
        private readonly IJwtTokenService _jwt = jwt;

        public async Task<string> Handle(LoginUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
            if (user == null || !VerifyPassword(request.Password, user.Password))
                throw new Exception("Invalid credentials.");

            return _jwt.GenerateToken(user);
        }

        private static bool VerifyPassword(string password, string hash)
        {
            using var sha = SHA256.Create();
            var computed = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return computed == hash;
        }
    }
}
