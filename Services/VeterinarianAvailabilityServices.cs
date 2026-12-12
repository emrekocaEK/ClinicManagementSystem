using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Services
{
    public class VeterinarianAvailabilityServices
    {
        private readonly AppDbContext _context;

        public VeterinarianAvailabilityServices(AppDbContext context)
        {
            _context = context;
        }

        // create update delete and list methods

        public async Task<VeterinarianAvailability?> GetVeterinarianAvailabilityByIdAsync(int id)
        {
            return await _context.VeterinarianAvailabilities.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsExistVeterinarianAvalilabityAsync(int id)
        {
            return await _context.VeterinarianAvailabilities.AnyAsync(x => x.Id == id);
        }

        public async Task<List<VeterinarianAvailability>> GetVeterinarianAvailabilitiesByVeterinarianIdAsync(int veterinarianId)
        {
            return await _context.VeterinarianAvailabilities
                .Where(x => x.VeterinarianId == veterinarianId && x.IsActive)
                .OrderBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .ToListAsync();

            // randevu ları ilk uygun saatten başlatmak için böyle bir sıralama yapılmıştır.
        }

        public async Task<List<VeterinarianAvailability>> GetVeterinarianAvailabilitiesAsync(int veterinarianId)
        {
            return await _context.VeterinarianAvailabilities
                .Where(x => x.VeterinarianId == veterinarianId && x.IsActive)
                .OrderBy(x => x.DayOfWeek)
                .ThenBy(x => x.StartTime)
                .ToListAsync();
        }

        // çakışma kontrolü için bir method
        private async Task<bool> HasOverlappingAvailabilityAsync(
            int veterinarianId,
            DayOfWeek dayOfWeek,
            TimeOnly startTime,
            TimeOnly endTime,
            int? excludeId = null)
        {

            return await _context.VeterinarianAvailabilities.AnyAsync(x =>
                x.VeterinarianId == veterinarianId &&
                x.DayOfWeek == dayOfWeek &&
                x.IsActive &&
                (!excludeId.HasValue || x.Id != excludeId.Value) &&
                startTime < x.EndTime &&
                endTime > x.StartTime
            );
        }

        //public class VeterinarianAvailability
        //{
        //    public int Id { get; set; }
        //    public DayOfWeek DayOfWeek { get; set; }
        //    public DateTime StartTime { get; set; }
        //    public DateTime EndTime { get; set; }
        //    public bool IsActive { get; set; }
        //    public int VeterinarianId { get; set; }
        //    public Veterinarian Veterinarian { get; set; } = null!;
        //}

        // heryerde güvenlik almak adına bütün kontroller yapılıyor herhangi bir saldırıya karşı önlem alınıyor.
        public async Task<bool> CreateVeterinarianAvailabilityAsync(
     CreateVeterinarianAvailabilityDto newAvailability)
        {
            if (!Enum.IsDefined(newAvailability.DayOfWeek))
                return false;

            if (newAvailability.StartTime >= newAvailability.EndTime)
                return false;

            bool veterinarianExists = await _context.Veterinarians
                .AnyAsync(x => x.Id == newAvailability.VeterinarianId);

            if (!veterinarianExists)
                return false;

            bool hasConflict = await HasOverlappingAvailabilityAsync(
                newAvailability.VeterinarianId,
                newAvailability.DayOfWeek,
                newAvailability.StartTime,
                newAvailability.EndTime
            );

            if (hasConflict)
                return false;

            VeterinarianAvailability createdAvailability =
                new VeterinarianAvailability
                {
                    DayOfWeek = newAvailability.DayOfWeek,
                    StartTime = newAvailability.StartTime,
                    EndTime = newAvailability.EndTime,
                    IsActive = true,
                    VeterinarianId = newAvailability.VeterinarianId
                };

            _context.VeterinarianAvailabilities.Add(createdAvailability);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateVeterinarianAvailabilityAsync(
            UpdateVeterinarianAvailabilityDto updatedAvailability)
        {
            var availability = await _context.VeterinarianAvailabilities
                .FirstOrDefaultAsync(x => x.Id == updatedAvailability.Id);

            if (availability == null)
                return false;

            if (!Enum.IsDefined(updatedAvailability.DayOfWeek))
                return false;

            if (updatedAvailability.StartTime >= updatedAvailability.EndTime)
                return false;

            if (updatedAvailability.IsActive)
            {
                bool hasConflict = await HasOverlappingAvailabilityAsync(
                    availability.VeterinarianId,
                    updatedAvailability.DayOfWeek,
                    updatedAvailability.StartTime,
                    updatedAvailability.EndTime,
                    updatedAvailability.Id
                );

                if (hasConflict)
                    return false;
            }

            availability.DayOfWeek = updatedAvailability.DayOfWeek;
            availability.StartTime = updatedAvailability.StartTime;
            availability.EndTime = updatedAvailability.EndTime;
            availability.IsActive = updatedAvailability.IsActive;

            _context.VeterinarianAvailabilities.Update(availability);// ne olur ne olmaz no tracking yok ise bu gerekli.

            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> RemoveVeterinarianAvailabilityAsync(int id)
        {
            VeterinarianAvailability? removedAvailability = await GetVeterinarianAvailabilityByIdAsync(id);

            if(removedAvailability == null) return false;

            _context.VeterinarianAvailabilities.Remove(removedAvailability);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<List<string>> GetAvailableTimeSlotsAsync(
            int veterinarianId,
            int serviceId,
            DateOnly appointmentDate)
        {
            // Hizmet süresini al.
            var service = await _context.Services
                .Where(x => x.Id == serviceId && x.IsActive)
                .Select(x => new { x.Duration })
                .FirstOrDefaultAsync();

            if (service == null || service.Duration <= 0)
                return new();


            // Veterinerin o günkü çalışma saatleri.
            var availabilities = await _context.VeterinarianAvailabilities
                .Where(x =>
                    x.VeterinarianId == veterinarianId &&
                    x.DayOfWeek == appointmentDate.DayOfWeek &&
                    x.IsActive)
                .OrderBy(x => x.StartTime)
                .ToListAsync();

            if (!availabilities.Any())
                return new();


            // O günkü mevcut randevular.
            DateTime dayStart = TimeConverterUtility.ConvertToUtc(
                appointmentDate.ToDateTime(TimeOnly.MinValue));

            DateTime dayEnd = TimeConverterUtility.ConvertToUtc(
                appointmentDate.AddDays(1).ToDateTime(TimeOnly.MinValue));

            var appointments = await _context.Appointments
                .Where(x =>
                    x.VeterinarianId == veterinarianId &&
                    (x.State == AppointmentStateEnum.Pending ||
                     x.State == AppointmentStateEnum.Confirmed) &&
                    x.StartAt < dayEnd &&
                    x.EndAt > dayStart)
                .Select(x => new { x.StartAt, x.EndAt })
                .ToListAsync();


            // Uygun saatleri oluştur.
            SortedSet<string> availableSlots = new();

            foreach (var availability in availabilities)
            {
                int start = availability.StartTime.Hour * 60
                            + availability.StartTime.Minute;

                int end = availability.EndTime.Hour * 60
                          + availability.EndTime.Minute;

                for (int minute = start;
                     minute + service.Duration <= end;
                     minute += 30)
                {
                    TimeOnly time = TimeOnly.FromTimeSpan(
                        TimeSpan.FromMinutes(minute));

                    DateTime localStart = appointmentDate.ToDateTime(time);
                    DateTime localEnd = localStart.AddMinutes(service.Duration);

                    DateTime startUtc = TimeConverterUtility.ConvertToUtc(localStart);
                    DateTime endUtc = TimeConverterUtility.ConvertToUtc(localEnd);

                    if (startUtc <= DateTime.UtcNow)
                        continue;

                    bool conflict = appointments.Any(x =>
                        startUtc < x.EndAt &&
                        endUtc > x.StartAt);

                    if (!conflict)
                        availableSlots.Add(time.ToString("HH:mm"));
                }
            }

            return availableSlots.ToList();
        }

    }
}
