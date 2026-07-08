using ContractDotCom.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractDotCom.DataAccess
{
    /// <summary>
    /// Entity Framework Core DbContext for the CETDB database.
    /// Connection string is supplied by the Presentation layer via config (see appsettings.json).
    /// </summary>
    public class CETDbContext : DbContext
    {
        public CETDbContext(DbContextOptions<CETDbContext> options) : base(options)
        {
        }

        public DbSet<UserDetails> UserDetails { get; set; } = null!;
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserDetails>(entity =>
            {
                entity.ToTable("User_Details");
                entity.HasKey(u => u.User_ID);
                entity.HasIndex(u => u.User_First_Name).IsUnique();
            });

            modelBuilder.Entity<EmployeeDetails>(entity =>
            {
                entity.ToTable("Employee_Details");
                entity.HasKey(e => e.Employee_ID);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
