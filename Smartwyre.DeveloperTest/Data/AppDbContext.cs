using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Smartwyre.DeveloperTest.Types;
public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Rebate> Rebates { get; set; }
    public DbSet<RebateCalculation> RebateCalculations { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Rebate>().HasKey(r => r.Identifier);
        modelBuilder.Entity<RebateCalculation>().HasKey(rc => rc.Id);

        modelBuilder.Entity<RebateCalculation>()
            .HasOne(rc => rc.Rebate)
            .WithMany()
            .HasForeignKey(rc => rc.RebateIdentifier)
            .HasPrincipalKey(r => r.Identifier);
    }
}