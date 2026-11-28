using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Services
{
    public class AppointmentServices
    {
        private static DateTime ConvertToUtc(DateTime localDateTime)
        {
            TimeZoneInfo turkeyTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

            DateTime unspecifiedDateTime = DateTime.SpecifyKind(
                localDateTime,
                DateTimeKind.Unspecified
            );

            return TimeZoneInfo.ConvertTimeToUtc(
                unspecifiedDateTime,
                turkeyTimeZone
            );
        }

        // Temel Id ile çekme oluşturma ve iptal etme 
        private readonly AppDbContext _context;

        public AppointmentServices(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {// .AsNoTracking() eklersen değişiklik yaptığında takip etmez,ileride optimizasyonda kullanılabilir.
            return await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Appointment>> GetUserAppointmentsByIdAsync(int userId)
        {
            return await _context.Appointments
                .Where(x => x.Animal.OwnerId == userId)
                .Include(x => x.Animal)
                .Include(x => x.Veterinarian)
                .Include(x => x.Service)
                .OrderByDescending(x => x.StartAt)
                .ToListAsync();
            //.Include(x => x.Animal)  bu şekilde diğer nesneleri içine koyabiliriz şimdilik kullanmayacağım ilerleyen aşamalarda karar veririz.
            // kullanmaya karar verildi
        }


        public async Task<bool> CreateAppointmentRequestAsync(
            CreateAppointmentRequestDto newAppointment)
        {
            Service? selectedService = await _context.Services
                .FirstOrDefaultAsync(x => x.Id == newAppointment.ServiceId);

            if (selectedService == null || !selectedService.IsActive)
                return false;

            if (selectedService.Price <= 0 || selectedService.Duration <= 0)
                return false;

            bool animalExists = await _context.Animals
                .AnyAsync(x => x.Id == newAppointment.AnimalId);

            if (!animalExists)
                return false;

            bool veterinarianOffersService = await _context.VeterinarianServices
                .AnyAsync(x =>
                    x.VeterinarianId == newAppointment.VeterinarianId &&
                    x.ServiceId == newAppointment.ServiceId);

            if (!veterinarianOffersService)
                return false;

            DateTime startAt = ConvertToUtc(newAppointment.StartAt);

            if (startAt <= DateTime.Now)
                return false;

            DateTime endAt = startAt
                .AddMinutes(selectedService.Duration);

            bool hasConflict = await _context.Appointments.AnyAsync(x =>
                x.VeterinarianId == newAppointment.VeterinarianId &&
                (x.State == AppointmentStateEnum.Pending ||
                 x.State == AppointmentStateEnum.Confirmed) &&
                startAt < x.EndAt &&
                endAt > x.StartAt);

            if (hasConflict)
                return false;

            Appointment createAppointment = new Appointment
            {
                StartAt = startAt,
                EndAt = endAt,
                CreatedAt = DateTime.UtcNow,

                AnimalId = newAppointment.AnimalId,
                VeterinarianId = newAppointment.VeterinarianId,
                ServiceId = newAppointment.ServiceId,
                ClinicId = newAppointment.ClinicId,

                PriceAtBooking = selectedService.Price,
                State = AppointmentStateEnum.Pending
            };

            _context.Appointments.Add(createAppointment);

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> CancelAppointmentRequestAsync(int id)
        {
            Appointment? currentAppointment = await GetAppointmentByIdAsync(id);

            if(currentAppointment == null) return false;
            if (currentAppointment.State != AppointmentStateEnum.Pending &&
                currentAppointment.State != AppointmentStateEnum.Confirmed)
                return false;

            currentAppointment.State = AppointmentStateEnum.Cancelled;
            currentAppointment.UpdatedAt = DateTime.UtcNow;

            // veritabanına bildir ve isteği sil.


            int result = await _context.SaveChangesAsync();
            return result > 0;
        }



        // Appointment onay , red ve inceleme raporu
        public async Task<bool> ApproveAppointmentAsync(int id)
        {
            Appointment? appointment = await GetAppointmentByIdAsync(id);

            if (appointment == null) return false; // appointment bulunamadı hatası
            if(appointment.State != AppointmentStateEnum.Pending) return false; // eğer pendingden farklıysa izin verilemez.

            appointment.State = Enums.AppointmentStateEnum.Confirmed;
            appointment.UpdatedAt = DateTime.UtcNow;

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> RejectAppointmentRequestAsync(RejectAppointmentDto rejectedAppointment)
        {
            Appointment? appointment = await GetAppointmentByIdAsync(rejectedAppointment.Id);

            if (appointment == null) return false; // appointment bulunamadı hatası
            if (appointment.State != AppointmentStateEnum.Pending) return false;

            appointment.RejectReason = rejectedAppointment.Reject_Reason;
            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.State = AppointmentStateEnum.Rejected;

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }
        public async Task<bool> ExaminationAppointmentRequestAsync(ExaminationAppointmentDto examinatedAppointment)
        {
            Appointment? appointment = await GetAppointmentByIdAsync(examinatedAppointment.Id);

            if (appointment == null) return false; // appointment bulunamadı hatası
            if (appointment.State != AppointmentStateEnum.Confirmed) return false; // randevu onaylanmadıysa da işlem yapılamaz.

            appointment.ExaminationNote = examinatedAppointment.Examination_Note;
            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.State = AppointmentStateEnum.Completed;

            int result = await _context.SaveChangesAsync();

            return result > 0;
        }


        // kullanıcının kendine ait istekleri ve veterinerin kendine gönderilen istekleri listelemesi ve hepsini çekme.

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments.ToListAsync();
        }

        public async Task<List<Appointment>> GetVeterinarianAppointmentsByIdAsync(int veterinarian_id)
        {
            return await _context.Appointments.Where(x => x.VeterinarianId == veterinarian_id).ToListAsync();
        }

        // diğer serviceslera eklenicek metotlar şimdilik buraya yazıyorum.

        public async Task<List<Service>> GetActiveServicesAsync()
        {
            return await _context.Services
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

    }
}
