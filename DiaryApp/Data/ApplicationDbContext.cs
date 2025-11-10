using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
    public DbSet<DiaryEntry> DiaryEntries { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<DiaryEntry>().HasData(
            new DiaryEntry { Id = 1, Title = "Went Shopping", Content = "Went to shopping with friends", CreatedOn = new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220) },
            new DiaryEntry { Id = 2, Title = "Art Class", Content = "Had fun at art class", CreatedOn = new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220) },
            new DiaryEntry { Id = 3, Title = "Went Riding", Content = "Wend riding and enjoyed well", CreatedOn = new DateTime(2025, 11, 8, 1, 36, 43, 387, DateTimeKind.Local).AddTicks(1220) }
            );
    }
}