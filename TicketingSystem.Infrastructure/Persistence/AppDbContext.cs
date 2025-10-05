using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
    {
        public DbSet<Ticket> Tickets => Set<Ticket>();

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
       
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();

                entity.HasMany(u => u.CreatedTickets)
                      .WithOne(t => t.CreatedByUser)
                      .HasForeignKey(t => t.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasMany(u => u.AssignedTickets)
                      .WithOne(t => t.AssignedToUser)
                      .HasForeignKey(t => t.AssignedToUserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.Property(t => t.Priority)
                      .HasConversion<string>();
                entity.Property(t => t.Status)
                      .HasConversion<string>();
            });          
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
          => await base.SaveChangesAsync(cancellationToken);
    }
}
