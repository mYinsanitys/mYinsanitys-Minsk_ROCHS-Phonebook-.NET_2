using Microsoft.EntityFrameworkCore;
using phonebook_api.Domain.Entities;
using System.Data;
using System.Numerics;

namespace phonebook_api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Phone> Phones => Set<Phone>();
        public DbSet<PhoneType> PhoneTypes => Set<PhoneType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "ADMIN" },
                new Role { Id = 2, Name = "USER" }
            );

            modelBuilder.Entity<PhoneType>().HasData(
                new PhoneType { Id = 1, Name = "MOBILE" },
                new PhoneType { Id = 2, Name = "HOME" },
                new PhoneType { Id = 3, Name = "WORK" }
            );
        }
    }
}