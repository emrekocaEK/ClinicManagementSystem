using ClinicManagement.Context;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.DbConfigurations
{
    public class DbInitializer
    {
        List<Service> defaultServices = new()
    {
        new Service
        {
            Name = "Genel Muayene",
            Description = "Genel sağlık kontrolü ve fiziksel muayene.",
            Price = 750f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Aşı Uygulaması",
            Description = "Hayvanın ihtiyacına uygun aşı uygulaması.",
            Price = 500f,
            Duration = 20,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Diş Muayenesi",
            Description = "Ağız ve diş sağlığının kontrolü.",
            Price = 600f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        },

        new Service
        {
            Name = "Laboratuvar Testi",
            Description = "Laboratuvar incelemesi ve test işlemleri.",
            Price = 900f,
            Duration = 30,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow
        }
    };
        // use the services for configure first building 
        // for example userservices, roleservices add base structs 
        // services should be readonly because we will use them for create base we shouldnt change them
        private readonly AppDbContext _context;

        public DbInitializer(AppDbContext context)
        {
            _context = context;
        }

        // temel yapılar alt kısımda initialize edilecek ve temel bileşenler oluşturulacak.
        public async Task InitializeAsync()
        {
            await SeedRolesAsync();
            await SeedProfessionsAsync();
            await SeedSpeciesAsync();
            await SeedBreedsAsync();
            await SeedServicesAsync();
        }

        //public enum UserRoleEnum
        //{
        //    Admin = 1,
        //    Veterinarian,
        //    Member,
        //    Manager,
        //    ClinicOwner,
        //    Staff
        //}
        private async Task<bool> SeedRolesAsync()
        {
            var existRoles = await _context.Roles.Select(x=> x.Name).ToListAsync();

            foreach(var role in Enum.GetValues<UserRoleEnum>())
            {
                var role_name = role.ToString();

                if (!existRoles.Contains(role_name))
                {
                    _context.Roles.Add(new Models.Role
                    {
                        Name = role_name,
                        Description = "Temel oluşturulan rollerden birisi",
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        private async Task SeedProfessionsAsync()
        {
            
        }

        private async Task SeedSpeciesAsync()
        {
            
        }

        private async Task SeedBreedsAsync()
        {
            
        }

        private async Task SeedServicesAsync()
        {

            // Veritabanında mevcut hizmet isimlerini al.
            var existingNames = await _context.Services
                .Select(x => x.Name)
                .ToListAsync();

            HashSet<string> serviceNames = new(
                existingNames.Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase
            );

            // Yalnızca mevcut olmayan hizmetleri ekle.
            foreach (var service in defaultServices)
            {
                if (serviceNames.Add(service.Name))
                {
                    await _context.Services.AddAsync(service);
                }
            }

            if (_context.ChangeTracker.HasChanges())
            {
                await _context.SaveChangesAsync();
            }
        }


    }
}
