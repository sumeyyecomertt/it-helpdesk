using HelpDesk.Core.Tickets;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data;

// IHD-50: stores tickets in a SQLite database with Entity Framework Core.
// Only storage is defined here; the business rules stay in HelpDesk.Core.
public sealed class HelpDeskDbContext : DbContext
{

        // IHD-52 / SR-14: the ticket's concurrency token, a database-only column (not part of Core).
    private const string VersionProperty = "Version";

    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var ticket = modelBuilder.Entity<Ticket>();

        ticket.ToTable("Tickets");

        // The ticket number (SR-08) is a database key, so it is kept out of the Core class.
        ticket.Property<int>("Id").ValueGeneratedOnAdd();
        ticket.HasKey("Id");

        ticket.Property(t => t.WhatHappened).IsRequired();
        ticket.Property(t => t.Where).IsRequired();
        ticket.Property(t => t.CreatedAt).IsRequired();
        ticket.Property(t => t.Status).HasConversion<string>().IsRequired();
        ticket.Property(t => t.AssignedTechnician);

        // IHD-58: the requester is stored so that each requester can list their own tickets (SR-10).
        ticket.Property(t => t.Requester);

        // IHD-56: the status history is not stored in the database yet.
        ticket.Ignore(t => t.History);
        
        // IHD-52 / SR-14: concurrency token. A save only updates the row if Version is
        // still the value that was read, so a second simultaneous change updates nothing.
                ticket.Property<int>(VersionProperty).IsConcurrencyToken();
    }

    
       public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        IncreaseVersionOfChangedTickets();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    private void IncreaseVersionOfChangedTickets()
    {
        foreach (var entry in ChangeTracker.Entries<Ticket>().Where(e => e.State == EntityState.Modified))
        {
            var version = entry.Property<int>(VersionProperty);
            version.CurrentValue = version.OriginalValue + 1;
        }
    }
}
