using Microsoft.EntityFrameworkCore;
using TicketManagement.Domain.Entities;

namespace TicketManagement.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Ticket> Tickets { get; }
    DbSet<Users> Users { get; }
    DbSet<UserRoles> Roles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}