using HelpDesk.Api.Auth;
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

    // IHD-72: user accounts for login (SR-01 – SR-03, NFR-03).
    public DbSet<UserAccount> Users => Set<UserAccount>();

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

        // SR-36: the On Hold reason is stored by name, like the status.
        // SR-47: TakenAt and ClosedAutomatically are stored by convention (public get, private set).
        ticket.Property(t => t.OnHoldReason).HasConversion<string>();

        // IHD-56: the status history is not stored in the database yet.
        ticket.Ignore(t => t.History);
        
        // IHD-52 / SR-14: concurrency token. A save only updates the row if Version is
        // still the value that was read, so a second simultaneous change updates nothing.
                ticket.Property<int>(VersionProperty).IsConcurrencyToken();

        // IHD-72: one account per email; only the password hash is stored (NFR-03).
        var user = modelBuilder.Entity<UserAccount>();
        user.ToTable("Users");
        user.HasKey(u => u.Id);
        user.Property(u => u.Email).IsRequired();
        user.HasIndex(u => u.Email).IsUnique();
        user.Property(u => u.DisplayName).IsRequired();
        user.Property(u => u.Role).HasConversion<string>().IsRequired();
        user.Property(u => u.PasswordHash).IsRequired();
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
