using Microsoft.EntityFrameworkCore;
using Rekrutacja.Models;

namespace Rekrutacja;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }
    
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Vacation> Vacations { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<VacationPackage> VacationPackages { get; set; }

    
}