using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Tasks;
using TeamTrack.Domain.Users;

namespace TeamTrack.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(user =>
        {
            user.OwnsOne(u => u.Email);
            user.OwnsOne(u => u.Password);
        });

        modelBuilder.Entity<ProjectTask>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade); 

        modelBuilder.Entity<ProjectTask>()
            .HasOne(t => t.AssignedUser)
            .WithMany()
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict); 
    }
    public DbSet<RevokedToken> RevokedTokens { get; set; }

    public DbSet<Project> Projects { get; set; } = default!;
    public DbSet<ProjectTask> Tasks { get; set; } = default!;
    public DbSet<ProjectTask> ProjectTasks { get; set; } = null!;

}
