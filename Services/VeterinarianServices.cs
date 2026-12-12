using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class VeterinarianServices
    {
        private readonly AppDbContext _context;

        public VeterinarianServices(AppDbContext context)
        {
            _context = context;
        }

        // Create Delete Update ve List işlemleri diğerleriyle aynı sadece filtreleme özellikleri ekleniyor.

        public async Task<Veterinarian?> GetVeterinarianByIdAsync(int id)
        {
            return await _context.Veterinarians.FirstOrDefaultAsync(x=> x.Id == id);
        }

        public async Task<Veterinarian?> GetVeterinarianDetailsByIdAsync(int id)
        {
            return await _context.Veterinarians
                .Include(x => x.User)
                .Include(x => x.Profession)
                .Include(x => x.Clinic)
                .FirstOrDefaultAsync(x => x.Id == id);
        }


        public async Task<Veterinarian?> GetVeterinarianByUserIdAsync(int user_id)
        {
            return await _context.Veterinarians.FirstOrDefaultAsync(x => x.UserId == user_id);
        }

        public async Task<bool> IsVeterinaryUserExistAsync(int user_id)
        {
            return await _context.Veterinarians.AnyAsync(x=> x.UserId == user_id);
        }

        public async Task<List<Veterinarian>> GetVeterinariansByProfessionIdAsync(int profession_id)
        {
            return await _context.Veterinarians.Where(x=> x.ProfessionId == profession_id).ToListAsync();
        }

        public async Task<List<Veterinarian>> GetVeterinariansByServiceAsync(
        int serviceId)
        {
            return await _context.Veterinarians
                .Where(v => _context.VeterinarianServices.Any(
                    vs => vs.VeterinarianId == v.Id &&
                          vs.ServiceId == serviceId))
                .Include(v => v.User)
                .Include(v => v.Profession)
                .ToListAsync();
        }

        public async Task<List<Veterinarian>> GetVeterinariansByClinicIdAsync(
           int clinicId)
        {
            return await _context.Veterinarians
                .Where(x => x.ClinicId == clinicId)
                .Include(x => x.User)
                .Include(x => x.Profession)
                .ToListAsync();
        }

        public async Task<List<Veterinarian>>
        GetVeterinariansByClinicAndServiceAsync(
            int clinicId,
            int serviceId)
        {
            return await _context.Veterinarians
                .Where(x =>
                    x.ClinicId == clinicId &&
                    x.User.IsActivate &&
                    _context.VeterinarianServices.Any(vs =>
                        vs.VeterinarianId == x.Id &&
                        vs.ServiceId == serviceId
                    )
                )
                .Include(x => x.User)
                .Include(x => x.Profession)
                .Include(x=> x.Clinic)
                .ToListAsync();
        }

        // bir de zamana göre filtreleme de ekleyelim mcp de kullanmak için

        public async Task<List<Veterinarian>> GetVeterinarianByClinicServiceAndDateAsync(
            int clinicId,
            int serviceId,
            DayOfWeek appointmentDate)
        {
            return await _context.Veterinarians
                .Where(x =>
                    x.ClinicId == clinicId &&
                    x.User.IsActivate &&
                    _context.VeterinarianServices.Any(vs =>
                        vs.VeterinarianId == x.Id &&
                        vs.ServiceId == serviceId
                    ) &&
                    _context.VeterinarianAvailabilities.Any(va =>
                        va.VeterinarianId == x.Id &&
                        va.DayOfWeek == appointmentDate
                    )
                )
                .Include(x => x.User)
                .Include(x => x.Profession)
                .Include(x => x.Clinic)
                .ToListAsync();
        }

        public async Task<List<Veterinarian>> GetAllVeterinariansAsync()
        {
            return await _context.Veterinarians
                .Where(x => x.User.IsActivate)
                .Include(x => x.Clinic)
                .OrderBy(x => x.FullName)
                .ToListAsync();
        }

        public async Task<bool> CreateVeterinarianAsync(CreateVeterinarianDto newVeterinarian)
        {
            string email = newVeterinarian.NewUser.Email
                
                .ToLowerInvariant();

            if (await _context.Users.AnyAsync(x => x.Email == email))
                return false;

            Role? veterinarianRole = await _context.Roles
                .FirstOrDefaultAsync(x => x.Name == "Veterinarian");

            if (veterinarianRole == null)
                throw new InvalidOperationException(
                    "Veterinarian rolü bulunamadı.");


            bool clinicExists = await _context.Clinics
                .AnyAsync(x => x.Id == newVeterinarian.ClinicId);

            if (!clinicExists)
                return false;


            Profession? selectedProfession = await _context.Professions
                .FirstOrDefaultAsync(
                    x => x.Id == newVeterinarian.ProfessionId);

            if (selectedProfession == null)
                return false;


            User createdUser = new User
            {
                Name = newVeterinarian.NewUser.Name,
                Surname = newVeterinarian.NewUser.Surname,
                Email = email,

                Password = HashUtility.hashPassword(
                    newVeterinarian.NewUser.Password),

                PhoneNumber = newVeterinarian.NewUser.PhoneNumber,

                RoleId = veterinarianRole.Id,

                IsActivate = true,
                CreatedAt = DateTime.UtcNow
            };


            Veterinarian createdVeterinarian = new Veterinarian
            {
                User = createdUser,

                FullName = $"{createdUser.Name} {createdUser.Surname}",

                ProfessionId = selectedProfession.Id,
                ProfessionName = selectedProfession.Name,

                LicenseNumber = newVeterinarian.LicenseNumber,
                ClinicId = newVeterinarian.ClinicId
            };


            _context.Veterinarians.Add(createdVeterinarian);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RemoveVeterinarianAsync(int id)
        {
            Veterinarian? deletedVeterinarian =
                await GetVeterinarianByIdAsync(id);
            
            if (deletedVeterinarian == null) return false;

            User? removedUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == deletedVeterinarian.UserId);

            if(removedUser == null) return false;

            // Geçmiş veya mevcut randevusu var mı?
            bool hasAppointments = await _context.Appointments
                .AnyAsync(x => x.VeterinarianId == id);

            if (hasAppointments)
                return false;

            _context.Veterinarians.Remove(deletedVeterinarian);
            _context.Users.Remove(removedUser);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateVeterinarianAsync(
            UpdateVeterinarianDto newVeterinarian)
        {
            Veterinarian? updatedVeterinarian =
                await _context.Veterinarians
                    .FirstOrDefaultAsync(x => x.Id == newVeterinarian.Id);

            if (updatedVeterinarian == null)
                return false;

            User? updatedUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == updatedVeterinarian.UserId);

            if (updatedUser == null)
                return false;

            bool clinicExists = await _context.Clinics
                .AnyAsync(x => x.Id == newVeterinarian.ClinicId);

            if (!clinicExists)
                return false;

            Profession? selectedProfession = await _context.Professions
                .FirstOrDefaultAsync(x => x.Id == newVeterinarian.ProfessionId);

            if (selectedProfession == null)
                return false;

            updatedUser.Name = newVeterinarian.Name;
            updatedUser.Surname = newVeterinarian.Surname;

            updatedVeterinarian.FullName =
                $"{updatedUser.Name} {updatedUser.Surname}";

            updatedVeterinarian.ProfessionId = selectedProfession.Id;
            updatedVeterinarian.ProfessionName = selectedProfession.Name;
            updatedVeterinarian.LicenseNumber =
                newVeterinarian.LicenseNumber;

            updatedVeterinarian.ClinicId = newVeterinarian.ClinicId;


            // 7. Kaydet
            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

    }
}
