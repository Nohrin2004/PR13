
using Microsoft.EntityFrameworkCore;
using PR12.Classes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PR12.DbConnection
{
    public class AppDbContext : DbContext
    {
        public DbSet<People> Peoples { get; set; }

        public DbSet<UserProfilecs> UserProfiles { get; set; }

        public DbSet<Role> Roles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-S1J39F3;Database=PR12Final;User Id = MCBORROW; Password = 2281337; TrustServerCertificate = True; ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<People>()
            .HasOne(s => s.UserProfile)
            .WithOne(ps => ps.People)
            .HasForeignKey<UserProfilecs>(ps => ps.PeopleId);

            modelBuilder.Entity<Role>() 
               .HasMany(g => g.Peoples)
               .WithOne(s => s.Role)
               .HasForeignKey(s => s.RoleId);
        }
    }
}
