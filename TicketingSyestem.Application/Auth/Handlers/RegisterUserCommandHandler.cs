using MediatR;
using System.Security.Cryptography;
using System.Text;
using TicketingSystem.Application.Auth.Commands;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TicketingSystem.Application.Auth.Handlers
{
    public class RegisterUserCommandHandler(IAppDbContext context) : IRequestHandler<RegisterUserCommand, string>
    {
        private readonly IAppDbContext _context = context;

        public async Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
                throw new Exception("Email already exists.");

            var hashed = HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                Password = hashed,
                FullName = request.FullName,
                Role = request.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return "User registered successfully.";
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
