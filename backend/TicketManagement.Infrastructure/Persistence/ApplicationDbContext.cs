using TicketManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TicketManagement.Application.Common.Interfaces;

namespace TicketManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Users> Users => Set<Users>();
    public DbSet<UserRoles> Roles => Set<UserRoles>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //ticket table 
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Summary)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(a => a.AcceptanceCriteria)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(a => a.Status)
                .IsRequired();
        });
        
        //users table
        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(100);
        });
        
        //user roles table
        modelBuilder.Entity<UserRoles>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.UserId)
                .IsRequired();

            entity.Property(a => a.Role)
                .IsRequired()
                .HasMaxLength(10);
        });
    }
}