using Microsoft.EntityFrameworkCore;
using ProjectInfos.Api.Models;

namespace ProjectInfos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Email = "luffy@test.com",
            Password = "L1234567",
            Name = "Monkey D. Luffy",
            Team = "Developers",
            JoinedAt = "2020-08-01",
            Avatar = "https://static.wikitide.net/deathbattlewiki/2/28/Portrait.monkeydluffy.png"
        },
        new User
        {
            Id = 2,
            Email = "zoro@test.com",
            Password = "Z1234567",
            Name = "Roronora Zoro",
            Team = "QA",
            JoinedAt = "2019-05-12",
            Avatar = "https://static.wikitide.net/deathbattlewiki/6/63/Portrait.roronoazoro.png"
        },
        new User
        {
            Id = 3,
            Email = "nami@test.com",
            Password = "N1234567",
            Name = "Nami Nami",
            Team = "Design",
            JoinedAt = "2020-07-20",
            Avatar = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRwDcj95wl0wXfJQol3hpBNix072Kw10ooAtQ&s"
        }
        );

        modelBuilder.Entity<Project>().HasData(
        // Luffy (UserId = 1)
        new Project { Id = 1, Name = "Project A", Score = 95, DurationInDays = 30, BugsCount = 1, MadeDadeline = true, UserId = 1 },
        new Project { Id = 2, Name = "Project B", Score = 68, DurationInDays = 45, BugsCount = 5, MadeDadeline = false, UserId = 1 },
        new Project { Id = 3, Name = "Project C", Score = 91, DurationInDays = 20, BugsCount = 0, MadeDadeline = true, UserId = 1 },

        // Zoro (UserId = 2)
        new Project { Id = 4, Name = "Project QA", Score = 83, DurationInDays = 25, BugsCount = 2, MadeDadeline = true, UserId = 2 },
        new Project { Id = 5, Name = "Testing", Score = 72, DurationInDays = 35, BugsCount = 4, MadeDadeline = false, UserId = 2 },

        // Nami (UserId = 3)
        new Project { Id = 6, Name = "UX Navigation", Score = 88, DurationInDays = 18, BugsCount = 1, MadeDadeline = true, UserId = 3 },
        new Project { Id = 7, Name = "Styling", Score = 94, DurationInDays = 12, BugsCount = 0, MadeDadeline = true, UserId = 3 }
        );
    }
}
