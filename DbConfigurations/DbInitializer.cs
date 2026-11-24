using ClinicManagement.Context;
using ClinicManagement.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.DbConfigurations
{
    public class DbInitializer
    {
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


    }
}
