using HelpDesk.Core.Tickets;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data;

// IHD-50: stores tickets in a SQLite database with Entity Framework Core.
// Only storage is defined here; the business rules stay in HelpDesk.Core.
public sealed class HelpDeskDbContext : DbContext
{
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
        
        // IHD-52 / SR-14: concurrency token. A save only updates the row if Version is
        // still the value that was read, so a second simultaneous change updates nothing.
        ticket.Property<int>("Version").IsConcurrencyToken();
    }

    
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        foreach (var entry in ChangeTracker.Entries<Ticket>().Where(e => e.State == EntityState.Modified))
        {
            var version = entry.Property<int>("Version");
            version.CurrentValue = version.OriginalValue + 1;
        }

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
}
