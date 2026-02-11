using IncidentManagement.Domain.Entities;
using IncidentManagement.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace IncidentManagement.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; } 
    public DbSet<Contact> Contacts { get; set; } 
    public DbSet<Incident> Incidents { get; set; } 
    public DbSet<AccountContact> AccountContacts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new ContactConfiguration());
        modelBuilder.ApplyConfiguration(new AccountContactConfiguration());
        modelBuilder.ApplyConfiguration(new IncidentConfiguration());
    }
}
