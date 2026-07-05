using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<OAuthAccount> OAuthAccounts { get; set; }
    public DbSet<CalendarEvent> CalendarEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User - Employee one to one
        modelBuilder.Entity<User>()
            .HasOne(u => u.Employee)
            .WithOne(e => e.User)
            .HasForeignKey<Employee>(e => e.UserId);

        // User - OAuthAccount one to many
        modelBuilder.Entity<OAuthAccount>()
            .HasOne(o => o.User)
            .WithMany(u => u.OAuthAccounts)
            .HasForeignKey(o => o.UserId);

        // Employee - CalendarEvent one to many
        modelBuilder.Entity<CalendarEvent>()
            .HasOne(c => c.Employee)
            .WithMany(e => e.CalendarEvents)
            .HasForeignKey(c => c.EmployeeId);
    }
}