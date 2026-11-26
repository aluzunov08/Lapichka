using Lapichka.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Lapichka.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Lapichka.Data.Entities.AnimalType> AnimalType { get; set; } = default!;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ApplicationUser> Users { get; set; }
        public Adoption Adoptions { get; set; }
        public Animal Animals { get; set; }
        public AnimalType AnimalTypes { get; set; }
        public Application Applications { get; set; }
        public PetProcedure PetProcedures { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Adoption>()
           .HasOne(s => s.Adopter)             
           .WithMany(t => t.RequestedAdoptions)         
           .HasForeignKey(s => s.AdopterId)
           .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Adoption>()
            .HasOne(s => s.Employee)
            .WithMany(t => t.ProcessedAdoptions)
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Adoption>()
            .HasOne(s => s.Animal)
            .WithMany(t => t.AdoptionRequest)
            .HasForeignKey(s => s.AnimalId);

            builder.Entity<Animal>()
            .HasOne(s => s.AnimalType)
            .WithMany(t => t.Animals)
            .HasForeignKey(s => s.TypeId);

            builder.Entity<PetProcedure>()
            .HasOne(s => s.Animal)
            .WithMany(t => t.PetProcedures)
            .HasForeignKey(s => s.AnimalId);

            builder.Entity<Application>()
            .HasOne(s => s.ApplicationUser)
            .WithMany(t => t.Applications)
            .HasForeignKey(s => s.UserId);

            builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "1",
                Name = Lapichka.Data.Constants.UserRoles.Admin,
                NormalizedName = Lapichka.Data.Constants.UserRoles.Admin.ToUpper(),
                ConcurrencyStamp = "11111111-1111-1111-1111-111111111111"
            },
            new IdentityRole
            {
                Id = "2",
                Name = Lapichka.Data.Constants.UserRoles.Employee,
                NormalizedName = Lapichka.Data.Constants.UserRoles.Employee.ToUpper(),
                ConcurrencyStamp = "22222222-2222-2222-2222-222222222222"
            },
            new IdentityRole
            {
                Id = "3",
                Name = Lapichka.Data.Constants.UserRoles.User,
                NormalizedName = Lapichka.Data.Constants.UserRoles.User.ToUpper(),
                ConcurrencyStamp = "33333333-3333-3333-3333-333333333333"
            });

        }

    }
}
