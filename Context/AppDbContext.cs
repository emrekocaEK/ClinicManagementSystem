using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        //tabloları veritabanına ekleyebiliyoruz. include the tables on the database 
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Breed> Breeds { get; set; }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Profession> Professions { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Species> Species { get; set; }
        public DbSet<SystemRecord> SystemRecords { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<VeterinarianAvailability> VeterinarianAvailabilities { get; set; }
        public DbSet<VeterinarianService> VeterinarianServices { get; set; }
        public DbSet<ClinicService> ClinicServices { get; set; }

        // bu tablolar arasındaki kısıtlamaları yazmayı unutma.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // tablolara şart ekleyebiliyoruz. we can including restricts to tables 
            base.OnModelCreating(modelBuilder);
            //project request action oluşursa request silinemez kural

                modelBuilder.Entity<Animal>()
                .Property(x => x.Birth)
                .HasColumnType("date");

            // aynı hizmeti 2 kez aynı kliniğe eklememek için kısıt. diğer tablodada index ekleyeceğim zaten.
            modelBuilder.Entity<ClinicService>()
                .HasIndex(x => new { x.ClinicId, x.ServiceId })
                .IsUnique();

            modelBuilder.Entity<Species>()
                .HasMany<Breed>()
                .WithOne(x => x.Species)
                .HasForeignKey(x => x.SpeciesId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Animal>()
                .HasOne(x => x.Species)
                .WithMany()
                .HasForeignKey(x => x.SpeciesId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Animal>()
                .HasOne(x => x.Breed)
                .WithMany()
                .HasForeignKey(x => x.BreedId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
