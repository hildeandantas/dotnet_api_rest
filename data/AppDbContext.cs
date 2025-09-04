using Microsoft.EntityFrameworkCore;


namespace App.Models;

public class AppDbContext : DbContext
{
    public DbSet<UserModel> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(connectionString: System.Environment.GetEnvironmentVariable("CONNECTION_STRING"));
        base.OnConfiguring(optionsBuilder);
    }
    
}