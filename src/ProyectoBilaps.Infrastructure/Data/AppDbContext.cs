using Microsoft.EntityFrameworkCore;
using ProyectoBilaps.Domain.Entities;

namespace ProyectoBilaps.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ===========================
        // DbSets
        // ===========================

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UsersRoles { get; set; }

        public DbSet<TypeTest> TypesTests { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<UserTest> UsersTests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // SEEDING de roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "Admin" },
                new Role { Id = 2, RoleName =  "InternalUser" },
                new Role { Id = 3, RoleName = "ExternalUser" }
            );
        }

    }
}
