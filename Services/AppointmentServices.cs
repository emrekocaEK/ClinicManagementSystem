using ClinicManagement.Context;
using ClinicManagement.DTOs;
using ClinicManagement.Enums;
using ClinicManagement.Models;
using ClinicManagement.Utility;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Services
{
    public class AppointmentServices
    {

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

            DateTime startAt = TimeConverterUtility.ConvertToUtc(newAppointment.StartAt);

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

        public async Task<bool> CancelAppointmentAsync(int appointmentId, int userId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(x =>
                    x.Id == appointmentId &&
                    x.Animal.OwnerId == userId);

            if (appointment == null)
                return false;

            if (appointment.State != AppointmentStateEnum.Pending &&
                appointment.State != AppointmentStateEnum.Confirmed)
                return false;

            if (appointment.StartAt <= DateTime.UtcNow)
                return false;

            appointment.State = AppointmentStateEnum.Cancelled;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        // Appointment onay , red ve inceleme raporu
        public async Task<bool> ApproveAppointmentAsync(
            int appointmentId,
            int veterinarianId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(x =>
                    x.Id == appointmentId &&
                    x.VeterinarianId == veterinarianId);

            if (appointment == null)
                return false;

            if (appointment.State != AppointmentStateEnum.Pending)
                return false;

            if (appointment.StartAt <= DateTime.UtcNow)
                return false;

            appointment.State = AppointmentStateEnum.Confirmed;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RejectAppointmentRequestAsync(
            RejectAppointmentDto dto,
            int veterinarianId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.Id &&
                    x.VeterinarianId == veterinarianId);

            if (appointment == null)
                return false;

            if (appointment.State != AppointmentStateEnum.Pending)
                return false;


            appointment.RejectReason = dto.RejectReason;
            appointment.State = AppointmentStateEnum.Rejected;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> ExaminationAppointmentRequestAsync(
            ExaminationAppointmentDto dto,
            int veterinarianId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.Id &&
                    x.VeterinarianId == veterinarianId);

            if (appointment == null)
                return false;

            if (appointment.State != AppointmentStateEnum.Confirmed)
                return false;

            //if (appointment.StartAt > DateTime.UtcNow)
            //    return false;   randevu tarihinden önce geldiyse eğer doktor onaylarsa burdan randevu ile hayvan incelenebilir.

            appointment.ExaminationNote = dto.ExaminationNote;
            appointment.State = AppointmentStateEnum.Completed;
            appointment.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }


        // kullanıcının kendine ait istekleri ve veterinerin kendine gönderilen istekleri listelemesi ve hepsini çekme.

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments.ToListAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsByVeterinarianIdAsync(int veterinarianId)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(x => x.VeterinarianId == veterinarianId)
                .Include(x => x.Animal)
                .Include(x => x.Service)
                .OrderBy(x => x.StartAt)
                .ToListAsync();
        }

        // ödevde istendiği gibi hizmetlerin ne kadar kazandırdığını bulmak için filtreleme
        public async Task<float> GetAppointmentSumByServiceId(int serviceId)
        {
            return await _context.Appointments.Where(x => x.ServiceId == serviceId 
            && x.State == AppointmentStateEnum.Completed)
                .SumAsync(x => x.PriceAtBooking);
        }

        public async Task<float> GetAppointmentSumByVeterinarianId(int veterinarianId)
        {
            return await _context.Appointments.Where(x=> x.VeterinarianId == veterinarianId 
            && x.State == AppointmentStateEnum.Completed)
                .SumAsync(x => x.PriceAtBooking);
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
